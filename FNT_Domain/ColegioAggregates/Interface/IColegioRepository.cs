namespace FNT_Domain.ColegioAggregates.Interface
{
    public interface IColegioRepository : IRepository<TblColegio>
    {
        Task<TblColegio> GetById(int id);        
    }
}
