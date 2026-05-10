namespace FNT_Domain.UbigeoAggregates.Interface
{
    public interface IUbigeoRepository : IRepository<TblLpai>
    {
        Task<IEnumerable<TblLpai>> GetAllCountries();
        Task<IEnumerable<TblLdepartamento>> GetAllDepartments();
        Task<IEnumerable<TblLprovincium>> GetAllProvincesByDepartment(string department);
        Task<IEnumerable<TblLdistrito>> GetAllDistrictsByProvince(string province);
    }
}
