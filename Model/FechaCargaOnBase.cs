using System;

namespace Carga_OnBase.Model
{
    public class FechaCargaOnBase
    {
        public string TipoDocumental { get; set; }
        public string CodRec { get; set; }
        public string NroTelf { get; set; }
        public DateTime? Fecha { get; set; }
        public string Llave { get; set; }

        public FechaCargaOnBase()
        {
        }

        public FechaCargaOnBase(string tipoDocumental, string codRec, string nroTelf, DateTime? fecha)
        {
            TipoDocumental = tipoDocumental;
            CodRec = codRec;
            NroTelf = nroTelf;
            Fecha = fecha;
        }

        public void GenerarLlave()
        {
            if (!string.IsNullOrEmpty(CodRec) && Fecha.HasValue && !string.IsNullOrEmpty(TipoDocumental))
            {
                Llave = $"{CodRec}-{Fecha.Value:dd/MM/yyyy}-{TipoDocumental}";
            }
        }
    }
}
