namespace FNT_Domain.ProgramaAggregates
{
    public class Programa
    {
        public string CodigoPrograma { get; set; } = null!;

        public string NombrePrograma { get; set; } = null!;

        public DateTime UltimaModificacion { get; set; }

        public string CodigoNivel { get; set; } = null!;

        public string NombreNivel { get; set; } = null!;

        public string IndicadorCurriculum { get; set; } = null!;
                
        public string? CodigoFacultad { get; set; }

        public string? NombreFacultad { get; set; }

        public string? CodigoDegree { get; set; }

        public string? NombreDegree { get; set; }

        public long VersionPrograma { get; set; }

        public string? NombreLargoPrograma { get; set; }

        public string? CodigoCampus { get; set; }

        public string? DescCampus { get; set; }

        public string? CodigoDepartamento { get; set; }

        public string? DescDepartamento { get; set; }


    }
}
