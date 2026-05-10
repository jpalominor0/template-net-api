
namespace FNT_Domain.NivelAggregates.Interface
{
    public interface INivelRepository : IRepository<Stvlevl>
    {
        Task<List<NivelDetail>> GetDetailAll();
        Task<NivelDetail> GetDetailById(string id);
        Task<IEnumerable<NivelDetail>> GetDetailByDivision(string division);
    }
}
