using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using Carga_OnBase.Model;
namespace Carga_OnBase.Repository
{
    public class FechaCargaOnBaseRepository
    {
        private readonly string _connectionString;

        public FechaCargaOnBaseRepository()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

            if (string.IsNullOrEmpty(_connectionString))
            {
                throw new InvalidOperationException("No se encontró la cadena de conexión 'DefaultConnection' en el archivo de configuración.");
            }

            // Log de la conexión (sin password para seguridad)
            var connInfo = _connectionString.Replace(_connectionString.Split(';')
                .FirstOrDefault(x => x.ToLower().Contains("password"))?.Split('=')[1] ?? "", "***");
            System.Diagnostics.Debug.WriteLine($"Connection String: {connInfo}");
        }

        public async Task<bool> LimpiarTablaAsync()
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    using (var command = new SqlCommand("TRUNCATE TABLE FECHA_CARGA_ON_BASE_TABLE", connection))
                    {
                        await command.ExecuteNonQueryAsync();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al limpiar la tabla: {ex.Message}", ex);
            }
        }

        public async Task<int> InsertarLoteAsync(List<FechaCargaOnBase> registros)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    // Crear DataTable para bulk insert
                    var dataTable = new DataTable();
                    dataTable.Columns.Add("Tipo_Documental", typeof(string));
                    dataTable.Columns.Add("COD_REC", typeof(string));
                    dataTable.Columns.Add("Nro_Telf", typeof(string));
                    dataTable.Columns.Add("FECHA", typeof(DateTime));
                    dataTable.Columns.Add("Llave", typeof(string));

                    // Llenar DataTable
                    foreach (var registro in registros)
                    {
                        var row = dataTable.NewRow();
                        row["Tipo_Documental"] = registro.TipoDocumental ?? (object)DBNull.Value;
                        row["COD_REC"] = registro.CodRec ?? (object)DBNull.Value;
                        row["Nro_Telf"] = registro.NroTelf ?? (object)DBNull.Value;
                        row["FECHA"] = registro.Fecha ?? (object)DBNull.Value;
                        row["LLAVE"] = registro.Llave ?? (object)DBNull.Value;
                        dataTable.Rows.Add(row);
                    }

                    // Usar SqlBulkCopy para inserción masiva
                    using (var bulkCopy = new SqlBulkCopy(connection))
                    {
                        bulkCopy.DestinationTableName = "FECHA_CARGA_ON_BASE_TABLE";
                        bulkCopy.BatchSize = 10000; // Procesar en lotes de 10K
                        bulkCopy.BulkCopyTimeout = 300; // 5 minutos timeout

                        // Mapear columnas explícitamente
                        bulkCopy.ColumnMappings.Add("Tipo_Documental", "Tipo_Documental");
                        bulkCopy.ColumnMappings.Add("COD_REC", "COD_REC");
                        bulkCopy.ColumnMappings.Add("Nro_Telf", "Nro_Telf");
                        bulkCopy.ColumnMappings.Add("FECHA", "FECHA");
                        bulkCopy.ColumnMappings.Add("LLAVE", "LLAVE");

                        await bulkCopy.WriteToServerAsync(dataTable);
                    }

                    return registros.Count;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al insertar lote: {ex.Message}", ex);
            }
        }

        public async Task<bool> TestConexionAsync()
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    // Test adicional con una consulta simple
                    using (var command = new SqlCommand("SELECT 1", connection))
                    {
                        await command.ExecuteScalarAsync();
                    }

                    return connection.State == ConnectionState.Open;
                }
            }
            catch (SqlException sqlEx)
            {
                throw new Exception($"Error de SQL Server: {sqlEx.Message} (Código: {sqlEx.Number})", sqlEx);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al conectar a la base de datos: {ex.Message}", ex);
            }
        }

        public async Task<bool> ValidarTablaExisteAsync()
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    var query = @"SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES 
                                WHERE TABLE_NAME = 'FECHA_CARGA_ON_BASE_TABLE'";

                    using (var command = new SqlCommand(query, connection))
                    {
                        var count = Convert.ToInt32(await command.ExecuteScalarAsync());
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al validar tabla: {ex.Message}", ex);
            }
        }
        
        public async Task<int> ContarRegistrosTablaAsync()
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    using (var command = new SqlCommand("SELECT COUNT(*) FROM FECHA_CARGA_ON_BASE_TABLE", connection))
                    {
                        return Convert.ToInt32(await command.ExecuteScalarAsync());
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al contar registros: {ex.Message}", ex);
            }
        }
    }
}