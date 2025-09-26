using Carga_OnBase.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Carga_OnBase.DTO
{
    public class CargaArchivoDTO
    {
        public string RutaArchivo { get; set; }
        public List<FechaCargaOnBase> Registros { get; set; }
        public int TotalRegistros { get; set; }
        public int RegistrosProcesados { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public bool ProcesoCompletado { get; set; }
        public List<string> Errores { get; set; }
        public List<string> Advertencias { get; set; }

        public CargaArchivoDTO()
        {
            Registros = new List<FechaCargaOnBase>();
            Errores = new List<string>();
            Advertencias = new List<string>();
            ProcesoCompletado = false;
        }

        public double PorcentajeProgreso
        {
            get
            {
                if (TotalRegistros == 0) return 0;
                return (double)RegistrosProcesados / TotalRegistros * 100;
            }
        }

        public TimeSpan? TiempoTranscurrido
        {
            get
            {
                if (FechaFin.HasValue)
                    return FechaFin.Value - FechaInicio;
                return DateTime.Now - FechaInicio;
            }
        }
    }
}
