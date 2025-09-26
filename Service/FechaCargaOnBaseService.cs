using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Carga_OnBase.DTO;
using Carga_OnBase.Model;
using Carga_OnBase.Repository;
using CsvHelper.Configuration;
using CsvHelper;

namespace CargaOnBase.Service
{
    public class FechaCargaOnBaseService
    {
        private readonly FechaCargaOnBaseRepository _repository;
        private const int TAMAÑO_LOTE = 50000; // Lotes más grandes para SqlBulkCopy

        public event EventHandler<string> LogEvent;
        public event EventHandler<double> ProgressEvent;

        public FechaCargaOnBaseService()
        {
            _repository = new FechaCargaOnBaseRepository();
        }

        public async Task<CargaArchivoDTO> ProcesarArchivoAsync(string rutaArchivo)
        {
            var dto = new CargaArchivoDTO
            {
                RutaArchivo = rutaArchivo,
                FechaInicio = DateTime.Now
            };

            try
            {
                // Validar archivo
                if (!File.Exists(rutaArchivo))
                {
                    dto.Errores.Add("El archivo especificado no existe.");
                    return dto;
                }

                // Validar que existe la tabla
                OnLog("Validando tabla de destino...");
                try
                {
                    if (!await _repository.ValidarTablaExisteAsync())
                    {
                        dto.Errores.Add("La tabla 'FECHA_CARGA_ON_BASE_TABLE' no existe en la base de datos.");
                        return dto;
                    }
                    OnLog("Tabla validada correctamente.");
                }
                catch (Exception tabEx)
                {
                    OnLog($"Error al validar tabla: {tabEx.Message}");
                    dto.Errores.Add($"Error al validar tabla: {tabEx.Message}");
                    return dto;
                }

                OnLog("Iniciando proceso de carga...");

                // Test conexión
                OnLog("Probando conexión a la base de datos...");
                try
                {
                    if (!await _repository.TestConexionAsync())
                    {
                        dto.Errores.Add("No se pudo conectar a la base de datos.");
                        return dto;
                    }
                    OnLog("Conexión exitosa.");
                }
                catch (Exception connEx)
                {
                    OnLog($"Error de conexión: {connEx.Message}");
                    dto.Errores.Add($"Error de conexión: {connEx.Message}");
                    return dto;
                }

                // Leer y validar archivo
                OnLog("Leyendo archivo...");
                dto.Registros = await LeerArchivoCSVAsync(rutaArchivo, dto);

                if (dto.Registros.Count == 0)
                {
                    dto.Errores.Add("No se encontraron registros válidos en el archivo.");
                    return dto;
                }

                dto.TotalRegistros = dto.Registros.Count;
                OnLog($"Se encontraron {dto.TotalRegistros} registros para procesar.");

                // Limpiar tabla
                OnLog("Limpiando tabla de destino...");
                await _repository.LimpiarTablaAsync();
                OnLog("Tabla limpiada exitosamente.");

                // Procesar en lotes
                OnLog("Iniciando inserción de registros...");
                await ProcesarEnLotesAsync(dto);

                // Verificar resultado final
                int totalEnBD = await _repository.ContarRegistrosTablaAsync();
                OnLog($"Proceso completado. Total de registros en BD: {totalEnBD}");
                OnLog($"Diferencia de registros entre Archivo y BD: {dto.TotalRegistros-totalEnBD}");
                dto.ProcesoCompletado = true;
                dto.FechaFin = DateTime.Now;

            }
            catch (Exception ex)
            {
                OnLog($"Error durante el proceso: {ex.Message}");
                dto.Errores.Add($"Error general: {ex.Message}");
                dto.FechaFin = DateTime.Now;
            }

            return dto;
        }

        private async Task<List<FechaCargaOnBase>> LeerArchivoCSVAsync(string rutaArchivo, CargaArchivoDTO dto)
        {
            var registros = new List<FechaCargaOnBase>();
            var lineasProcesadas = 0;
            var erroresProcesados = 0;
            var inicioLectura = DateTime.Now;

            try
            {
                OnLog("Leyendo archivo...");

                var config = new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    HasHeaderRecord = true,
                    Delimiter = ",",
                    BadDataFound = null,
                    IgnoreBlankLines = true,
                    TrimOptions = TrimOptions.Trim,
                    MissingFieldFound = null,
                };

                await Task.Run(() =>
                {
                    using (var reader = new StreamReader(rutaArchivo))
                    using (var csv = new CsvReader(reader, config))
                    {
                        // Validar encabezados
                        csv.Read();
                        csv.ReadHeader();
                        var encabezado = csv.HeaderRecord;

                        var columnasRequeridas = new[] { "Tipo_Documental", "COD_REC", "Nro_Telf", "FECHA" };
                        foreach (var col in columnasRequeridas)
                        {
                            if (!encabezado.Contains(col))
                            {
                                dto.Errores.Add($"Columna requerida '{col}' no encontrada en el archivo.");
                                return;
                            }
                        }

                        // Iterar registros
                        while (csv.Read())
                        {
                            lineasProcesadas++;
                            try
                            {
                                var registro = new FechaCargaOnBase
                                {
                                    TipoDocumental = csv.GetField("Tipo_Documental"),
                                    CodRec = csv.GetField("COD_REC"),
                                    NroTelf = csv.GetField("Nro_Telf"),
                                    Fecha = ParsearFecha(csv.GetField("FECHA"), lineasProcesadas + 1, dto)
                                };

                                registro.GenerarLlave();
                                registros.Add(registro);
                            }
                            catch (Exception ex)
                            {
                                erroresProcesados++;
                                var mensaje = $"Línea {lineasProcesadas + 1}: Error al procesar - {ex.Message}";
                                dto.Advertencias.Add(mensaje);
                                OnLog($"{mensaje} (Total errores hasta ahora: {erroresProcesados:N0})");
                            }

                            if (lineasProcesadas % 10000 == 0)
                            {
                                OnLog($"Procesando línea {lineasProcesadas:N0} (Errores: {erroresProcesados:N0})...");
                            }
                        }
                    }
                });

                var tiempoTotal = DateTime.Now - inicioLectura;
                var velocidad = lineasProcesadas / tiempoTotal.TotalSeconds;

                OnLog($"Procesamiento completado: {lineasProcesadas:N0} líneas procesadas, {registros.Count:N0} registros válidos, {erroresProcesados:N0} con error.");
                OnLog($"Tiempo total: {tiempoTotal.TotalSeconds:F1}s ({velocidad:F0} líneas/s)");
            }
            catch (Exception ex)
            {
                dto.Errores.Add($"Error al leer el archivo: {ex.Message}");
            }

            return registros;
        }

        private async Task ProcesarEnLotesAsync(CargaArchivoDTO dto)
        {
            var registrosProcesados = 0;
            var inicioLotes = DateTime.Now;

            OnLog($"Iniciando inserción masiva en lotes de {TAMAÑO_LOTE:N0} registros...");

            for (int i = 0; i < dto.Registros.Count; i += TAMAÑO_LOTE)
            {
                var lote = dto.Registros.Skip(i).Take(TAMAÑO_LOTE).ToList();
                var inicioLote = DateTime.Now;

                try
                {
                    await _repository.InsertarLoteAsync(lote);
                    registrosProcesados += lote.Count;
                    dto.RegistrosProcesados = registrosProcesados;

                    var tiempoLote = DateTime.Now - inicioLote;
                    var velocidad = lote.Count / tiempoLote.TotalSeconds;

                    var progreso = (double)registrosProcesados / dto.TotalRegistros * 100;
                    OnProgress(progreso);

                    OnLog($"Lote {i / TAMAÑO_LOTE + 1}: {lote.Count:N0} registros en {tiempoLote.TotalSeconds:F1}s ({velocidad:F0} reg/s) - {progreso:F1}% completado");
                }
                catch (Exception ex)
                {
                    dto.Errores.Add($"Error al procesar lote {i / TAMAÑO_LOTE + 1}: {ex.Message}");
                }
            }

            var tiempoTotal = DateTime.Now - inicioLotes;
            var velocidadPromedio = registrosProcesados / tiempoTotal.TotalSeconds;
            OnLog($"Inserción completada: {registrosProcesados:N0} registros en {tiempoTotal.TotalSeconds:F1}s (promedio: {velocidadPromedio:F0} reg/s)");
        }

        private string GetCampoSeguro(string[] campos, int indice)
        {
            if (indice >= 0 && indice < campos.Length)
            {
                var valor = campos[indice]?.Trim();
                return string.IsNullOrEmpty(valor) ? null : valor;
            }
            return null;
        }

        private DateTime? ParsearFecha(string fechaTexto, int numeroLinea, CargaArchivoDTO dto)
        {
            if (string.IsNullOrWhiteSpace(fechaTexto))
                return null;

            var formatosFecha = new[]
            {
                "yyyy-MM-dd",
                "dd/MM/yyyy",
                "MM/dd/yyyy",
                "dd-MM-yyyy",
                "yyyy/MM/dd"
            };

            foreach (var formato in formatosFecha)
            {
                if (DateTime.TryParseExact(fechaTexto, formato, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fecha))
                {
                    return fecha;
                }
            }

            dto.Advertencias.Add($"Línea {numeroLinea}: No se pudo parsear la fecha '{fechaTexto}'");
            return null;
        }

        protected virtual void OnLog(string mensaje)
        {
            LogEvent?.Invoke(this, $"[{DateTime.Now:HH:mm:ss}] {mensaje}");
        }

        protected virtual void OnProgress(double porcentaje)
        {
            ProgressEvent?.Invoke(this, porcentaje);
        }
    }
}