namespace FNT_Domain.SedeAggregates.Interface
{
    public interface ISedeRepository : IRepository<Gtvdicd>
    {
        Task<Gtvdicd> GetById(string id);
        Task<IEnumerable<CampusDetalle>> GetAllDetail();
        Task<CampusDetalle> GetCampusById(string id);
        Task<IEnumerable<CampusDetalle>> GetCampusByNivelDepartamento(string nivel, string departamento);
    }
}
