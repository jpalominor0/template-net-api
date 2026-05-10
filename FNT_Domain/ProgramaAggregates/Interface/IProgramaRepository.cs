
namespace FNT_Domain.ProgramaAggregates.Interface
{
    public interface IProgramaRepository : IRepository<Programa>
    {
        Task<Programa> GetById(string id);
        Task<IEnumerable<Programa>> GetPorNivel(string nivel);

        Task<IEnumerable<Programa>> GetPorNivelDepartamentoCampus(string nivel, string departamento, string campus);
        Task<IEnumerable<Carrera>> GetCarreraPorNivelDepartamentoCampus(string nivel, string departamento, string campus);
    }
}
