using Carga_OnBase.DTO;
using Carga_OnBase.View;
using CargaOnBase.Service;
using System;
using System.Windows.Forms;

namespace Carga_OnBase.Controller
{
    public class FechaCargaOnBaseController
    {
            private readonly FechaCargaOnBaseService _service;
            private readonly SftpService _sftpService;
            private readonly MainCargaOnBase _view;
            private CargaArchivoDTO _cargaActual;

            public FechaCargaOnBaseController(MainCargaOnBase view)
            {
                _view = view;
                _service = new FechaCargaOnBaseService();
                _sftpService = new SftpService(); 
                // Suscribirse a eventos del servicio
                _service.LogEvent += OnServiceLog;
                _service.ProgressEvent += OnServiceProgress;

                // Suscribirse a eventos de la vista
                _view.SeleccionarArchivoEvent += OnSeleccionarArchivo;
                _view.IniciarProcesoEvent += OnIniciarProceso;
                _view.InitProcessEvent += OnInitProcess;
        }
        public async void EjecutarProcesoPrincipal()
        {
            _view.AgregarLog("=== INICIANDO PROCESO DE CARGA TIPO DOCUMENTALES ON BASE ===");
            _view.AgregarLog($"Hola. Fecha:{DateTime.Now} ");
            try
            {
                // Preparar UI para el proceso
                _view.HabilitarControles(false);
                _sftpService.LimpiarCarpetaTemp("D:\\Diario\\TipoDocumentalesOnBase\\temp");
                _view.ReiniciarProgreso();
                _view.AgregarLog("=== INICIANDO BÚSQUEDA DE ARCHIVO ===");
                _view.AgregarLog(await _sftpService.DownloadFile("Cartas_Cargos_Onbase.txt",
                    "D:\\Diario\\TipoDocumentalesOnBase\\temp"));


                // Ejecutar proceso
                _cargaActual = await _service.ProcesarArchivoAsync("D:\\Diario\\TipoDocumentalesOnBase\\temp\\Cartas_Cargos_Onbase.txt");

                // Mostrar resultado final
                MostrarResultadoFinal();
            }
            catch (Exception ex)
            {
                _view.AgregarLog($"ERROR CRÍTICO: {ex.Message}");
                _view.MostrarError($"Error durante el proceso: {ex.Message}");
            }
            finally
            {
                // Restaurar UI
                _view.HabilitarControles(true);
                _view.CompletarProgreso();
            }
            // Aquí pones lo que haces cuando se lanza InitProcessEvent
        }

        private void OnSeleccionarArchivo(object sender, EventArgs e)
            {
                try
                {
                    using (var openFileDialog = new OpenFileDialog())
                    {
                        openFileDialog.Filter = "Archivos CSV (*.csv)|*.csv|Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*";
                        openFileDialog.FilterIndex = 1;
                        openFileDialog.Title = "Seleccionar archivo de datos";

                        if (openFileDialog.ShowDialog() == DialogResult.OK)
                        {
                            var rutaArchivo = openFileDialog.FileName;
                            _view.EstablecerRutaArchivo(rutaArchivo);
                            _view.HabilitarBotonIniciar(true);
                            _view.AgregarLog($"Archivo seleccionado: {rutaArchivo}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    _view.MostrarError($"Error al seleccionar archivo: {ex.Message}");
                }
            }
        private async void OnInitProcess(object sender, EventArgs e) {
            _view.AgregarLog("=== INICIANDO PROCESO DE CARGA TIPO DOCUMENTALES ON BASE ===");
            _view.AgregarLog($"Hola. Fecha:{DateTime.Now} ");
            try
            {
                // Preparar UI para el proceso
                _view.HabilitarControles(false);
                _sftpService.LimpiarCarpetaTemp("D:\\Diario\\TipoDocumentalesOnBase\\temp");
                _view.ReiniciarProgreso();
                _view.AgregarLog("=== INICIANDO BÚSQUEDA DE ARCHIVO ===");
                _view.AgregarLog(await _sftpService.DownloadFile("Cartas_Cargos_Onbase.txt", 
                    "D:\\Diario\\TipoDocumentalesOnBase\\temp"));
                

                // Ejecutar proceso
                _cargaActual = await _service.ProcesarArchivoAsync("D:\\Diario\\TipoDocumentalesOnBase\\temp\\Cartas_Cargos_Onbase.txt");

                // Mostrar resultado final
                MostrarResultadoFinal();
            }
            catch (Exception ex)
            {
                _view.AgregarLog($"ERROR CRÍTICO: {ex.Message}");
                _view.MostrarError($"Error durante el proceso: {ex.Message}");
            }
            finally
            {
                // Restaurar UI
                _view.HabilitarControles(true);
                _view.CompletarProgreso();
            }
        }

            private async void OnIniciarProceso(object sender, EventArgs e)
            {
                if (string.IsNullOrEmpty(_view.RutaArchivoSeleccionado))
                {
                    _view.MostrarError("Por favor, seleccione un archivo primero.");
                    return;
                }

                try
                {
                    // Preparar UI para el proceso
                    _view.HabilitarControles(false);
                    _view.ReiniciarProgreso();
                    _view.LimpiarLog();

                    _view.AgregarLog("=== INICIANDO PROCESO DE CARGA ===");

                    // Ejecutar proceso
                    _cargaActual = await _service.ProcesarArchivoAsync(_view.RutaArchivoSeleccionado);

                    // Mostrar resultado final
                    MostrarResultadoFinal();
                }
                catch (Exception ex)
                {
                    _view.AgregarLog($"ERROR CRÍTICO: {ex.Message}");
                    _view.MostrarError($"Error durante el proceso: {ex.Message}");
                }
                finally
                {
                    // Restaurar UI
                    _view.HabilitarControles(true);
                    _view.CompletarProgreso();
                }
            }

            private void MostrarResultadoFinal()
            {
                if (_cargaActual == null) return;

                _view.AgregarLog("=== RESUMEN DEL PROCESO ===");

                if (_cargaActual.ProcesoCompletado)
                {
                    _view.AgregarLog($"✓ PROCESO COMPLETADO EXITOSAMENTE");
                    _view.AgregarLog($"✓ Total de registros procesados: {_cargaActual.RegistrosProcesados}");

                    if (_cargaActual.TiempoTranscurrido.HasValue)
                    {
                        _view.AgregarLog($"✓ Tiempo transcurrido: {_cargaActual.TiempoTranscurrido.Value:mm\\:ss}");
                    }
                }
                else
                {
                    _view.AgregarLog($"✗ PROCESO TERMINADO CON ERRORES");
                }

                // Mostrar errores
                if (_cargaActual.Errores.Count > 0)
                {
                    _view.AgregarLog($"⚠ ERRORES ENCONTRADOS ({_cargaActual.Errores.Count}):");
                    foreach (var error in _cargaActual.Errores)
                    {
                        _view.AgregarLog($"   - {error}");
                    }
                }

                // Mostrar advertencias
                if (_cargaActual.Advertencias.Count > 0)
                {
                    _view.AgregarLog($"⚠ ADVERTENCIAS ({_cargaActual.Advertencias.Count}):");

                    // Mostrar solo las primeras 10 advertencias para no saturar el log
                    var advertenciasAMostrar = _cargaActual.Advertencias.Count > 10 ? 10 : _cargaActual.Advertencias.Count;

                    for (int i = 0; i < advertenciasAMostrar; i++)
                    {
                        _view.AgregarLog($"   - {_cargaActual.Advertencias[i]}");
                    }

                    if (_cargaActual.Advertencias.Count > 10)
                    {
                        _view.AgregarLog($"   ... y {_cargaActual.Advertencias.Count - 10} advertencias más.");
                    }
                }

                _view.AgregarLog("=== FIN DEL PROCESO ===");

                // Mostrar mensaje final al usuario
                if (_cargaActual.ProcesoCompletado && _cargaActual.Errores.Count == 0)
                {
                    _view.MostrarInformacion($"Proceso completado exitosamente.\nRegistros procesados: {_cargaActual.RegistrosProcesados}");
                }
                else if (_cargaActual.Errores.Count > 0)
                {
                    _view.MostrarAdvertencia($"Proceso terminado con {_cargaActual.Errores.Count} errores. Revise el log para más detalles.");
                }
            }

            private void OnServiceLog(object sender, string mensaje)
            {
                // Ejecutar en el hilo de la UI
                if (_view.InvokeRequired)
                {
                    _view.Invoke(new Action<string>(_view.AgregarLog), mensaje);
                }
                else
                {
                    _view.AgregarLog(mensaje);
                }
            }

            private void OnServiceProgress(object sender, double porcentaje)
            {
                // Ejecutar en el hilo de la UI
                if (_view.InvokeRequired)
                {
                    _view.Invoke(new Action<int>(_view.ActualizarProgreso), (int)porcentaje);
                }
                else
                {
                    _view.ActualizarProgreso((int)porcentaje);
                }
            }

            public void InicializarVista()
            {
                _view.HabilitarBotonIniciar(false);
                _view.AgregarLog("Aplicación iniciada. Seleccione un archivo para comenzar.");
            }
        }
}
