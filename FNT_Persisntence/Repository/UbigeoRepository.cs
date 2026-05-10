
namespace FNT_Persistence.Repository
{
    public class UbigeoRepository : RepositoryUcci<TblLpai>, IUbigeoRepository
    {
        public UbigeoRepository(UcciContext context) : base(context)
        {

        }

        public async Task<IEnumerable<TblLpai>> GetAllCountries()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task<IEnumerable<TblLdepartamento>> GetAllDepartments()
        {
            return await _context.TblLdepartamentos.ToListAsync();
        }

        public async Task<IEnumerable<TblLdistrito>> GetAllDistrictsByProvince(string province)
        {
            return await _context.TblLdistritos.Where(a => a.Idprovincia == province).ToListAsync();
        }

        public async Task<IEnumerable<TblLprovincium>> GetAllProvincesByDepartment(string department)
        {
            return await _context.TblLprovincia.Where(a => a.Iddepartamento == department).ToListAsync();
        }
    }
}
