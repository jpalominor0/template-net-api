
namespace FNT_Domain.AlumnoAggregates.Interface
{
    public interface IAlumnoRepository
    {
        Task<IEnumerable<Alumno>> GetAlumnoPorPidm(int pidm);
        Task<IEnumerable<Alumno>> GetAlumnoPorCodigoAlumno(string codigoalumno);
        Task<EstadoAlumno> GetEstadoAlumnoPorNivelProgramaPeriodo(int pidm, string nivel, string programa, string periodo);
    }
}
