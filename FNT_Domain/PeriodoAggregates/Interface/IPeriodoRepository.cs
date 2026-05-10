namespace FNT_Domain.PeriodoAggregates.Interface
{
    public interface IPeriodoRepository : IRepository<Stvterm>
    {
        Task<IEnumerable<Stvterm>> GetPeriodoDetalle();
        Task<IEnumerable<Stvterm>> GetPeriodoByNivel(string nivel);
    }
}
