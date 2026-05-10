namespace FNT_Domain.DepartmanentoAggregates.Interface
{
    public interface IDepartamentoRepository : IRepository<Stvdept>
    {
        Task<Stvdept> GetById(string id);
        Task<IEnumerable<Stvdept>> GetByNivel(string nivel);

        
    }
}
