
namespace FNT_Domain.AdmisionAggregates
{
    public class AdmisionCIC
    {
        public long Pidm { get; set; }
        public string Periodo { get; set; }
        public DateTime InicioNRC { get; set; }
        public string CodigoAdmision { get; set; }
        public string Major { get; set; }
        public string Programa { get; set; }
        public string Campus {  get; set; }
        public string Departamento { get; set; }
        public string Nivel { get; set; }
        public int Prioridad { get; set; }
    }
}
