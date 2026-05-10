
using FNT_Domain.AdmisionAggregates.Interface;
using FNT_Domain.CuentaCorrienteAggregates.Interface;
using FNT_Domain.ProgramaAggregates.Interface;

namespace FNT_Domain
{
    public interface IUnitOfWork : IDisposable
    {
        IPeriodoRepository Periodo { get; }
        IProgramaRepository Programa {  get; }
        IMatriculaRepository Matricula {  get; }
        IAlumnoRepository Alumno {  get; } 
        INivelRepository Nivel {  get; }
        ISedeRepository Sede { get; }
        IFacultadRepository Facultad {  get; }
        IDepartamentoRepository Departamento { get; }
        ICuentaCorrienteBannerRepository CuentaCorrienteBanner { get; }
        IAdmisionCIERepository AdmisionCIE { get; }
        IDbTransaction BeginTransaction();
    }
}
