namespace FNT_Domain.FacultadAggregates.Interface
{
    public interface IFacultadRepository : IRepository<Stvcoll>
    {
        Task<Stvcoll> GetById(string id);
    }
}
