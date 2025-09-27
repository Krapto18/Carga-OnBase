using Renci.SshNet;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace CargaOnBase.Service
{
    public class SftpService
    {

            private readonly string host;
            private readonly int port;
            private readonly string user;
            private readonly string pass;
            private readonly string remotePath;
            public event EventHandler<string> LogEvent;
        public SftpService()
            {
                host = ConfigurationManager.AppSettings["SftpHost"];
                port = int.Parse(ConfigurationManager.AppSettings["SftpPort"]);
                user = ConfigurationManager.AppSettings["SftpUser"];
                pass = ConfigurationManager.AppSettings["SftpPass"];
                remotePath = ConfigurationManager.AppSettings["SftpRemotePath"];
            }
        public void LimpiarCarpetaTemp(string rutaCarpeta)
        {
            if (Directory.Exists(rutaCarpeta))
            {
                // Borra toda la carpeta con su contenido
                Directory.Delete(rutaCarpeta, true);
            }
        }
        public void UploadFile(string localFilePath, string remoteFileName)
            {
                using (var client = new SftpClient(host, port, user, pass))
                {
                    client.Connect();
                    if (!client.IsConnected)
                        throw new Exception("No se pudo conectar al servidor SFTP.");

                    using (var fs = File.OpenRead(localFilePath))
                    {
                        client.UploadFile(fs, $"{remotePath}/{remoteFileName}", true);
                    }

                    client.Disconnect();
                }
            }

        public async Task<string> DownloadFile(string remoteFileName, string localFolderPath)
        {
            using (var client = new SftpClient(host, port, user, pass))
            {
                client.Connect();
                if (!client.IsConnected)
                    return "No se pudo conectar al servidor SFTP.";

                // Asegurarse de que la carpeta local exista
                if (!Directory.Exists(localFolderPath))
                    Directory.CreateDirectory(localFolderPath);

                // Construir la ruta final del archivo
                string localFilePath = Path.Combine(localFolderPath, remoteFileName);

                // Sobrescribir el archivo si ya existe
                using (var fs = new FileStream(localFilePath, FileMode.Create, FileAccess.Write))
                {
                    client.DownloadFile($"{remotePath}/{remoteFileName}", fs);
                }

                client.Disconnect();
            }

            return "Archivo descargado";
        }

        public void ListarArchivos() {
                using (var client = new SftpClient(host, port, user, pass))
                {
                    client.Connect();
                    if (!client.IsConnected)
                        throw new Exception("No se pudo conectar al servidor SFTP.");

                    var archivos = client.ListDirectory(remotePath);
                    Console.WriteLine($"📂 Archivos en {remotePath}:");
                    foreach (var archivo in archivos)
                    {
                        if (!archivo.Name.StartsWith(".")) // evita "." y ".."
                            Console.WriteLine($"{archivo.Name}  ({archivo.Length:N0} bytes)");
                    }

                    client.Disconnect();
                }
        }
        protected virtual void OnLog(string mensaje) {
            LogEvent?.Invoke(this, $"[{DateTime.Now:HH:mm:ss}] {mensaje}");
        }
    }

}
