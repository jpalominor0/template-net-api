
namespace FNT_Application.DTOs
{
    public class AlumnoDTO
    {
        public string? CodigoAlumno { get; set; }
        public int Pidm { get; set; }
        public string? Apellidos { get; set; }
        public string? Nombres { get; set; }
        public List<AlumnoNivelDTO>? Niveles { get; set; }
    }

    public class AlumnoNivelDTO
    {
        public string? CodigoNivel { get; set; }
        public string? NombreNivel { get; set; }

        public List<AlumnoDepartamentoDTO>? Departamentos { get; set; }
    }

    public class AlumnoDepartamentoDTO
    {
        public string? CodigoDepartamento { get; set; }
        public string? NombreDepartamento { get; set; }
        public List<AlumnoProgramaDTO>? Programas { get; set; }

    }

    public class AlumnoProgramaDTO
    {
        public string? CodigoFacultad { get; set; }
        public string? NombreFacultad { get; set; }
        public string? CodigoPrograma { get; set; }
        public string? NombrePrograma { get; set; }
        public string? CodigoCampus { get; set; }
        public string? NombreCampus { get; set; }
        public string? PlanEstudio { get; set; }
        public string? UltimaMatricula { get; set; }
        public decimal? PromedioGeneral { get; set; }
        public string? EstadoAlumno { get; set; }
    }
}
