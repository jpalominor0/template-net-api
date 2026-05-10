
namespace FNT_Persistence.Repository
{
    public class NivelRepository : Repository<Stvlevl>, INivelRepository
    {
        public NivelRepository(AcademicContext context) : base(context)
        {

        }

        public async Task<List<NivelDetail>> GetDetailAll()
        {
            var company = await (from a in _context.Stvlevls
                                 join b in _context.Govsdavs on a.StvlevlCode equals b.GovsdavPkParenttab
                                 where b.GovsdavTableName == Constants.LevelTableName
                                 && b.GovsdavAttrName == Constants.LevelDependency
                                 select new NivelDetail
                                 {
                                     Compania = b.GovsdavValueAsChar,
                                     Codigo = a.StvlevlCode,
                                     Descripcion = a.StvlevlDesc,
                                     FechaModificacion = a.StvlevlActivityDate,
                                     UsuarioModificacion = a.StvlevlUserId
                                 }).ToListAsync();

            var data = await (from a in _context.Stvlevls
                              join b in _context.Govsdavs on a.StvlevlCode equals b.GovsdavPkParenttab
                              where b.GovsdavTableName == Constants.LevelTableName
                              && b.GovsdavAttrName == Constants.LevelGroupPortal
                              select new NivelDetail
                              {
                                  AgrupacionPortal = b.GovsdavValueAsChar,
                                  Codigo = a.StvlevlCode,
                                  Descripcion = a.StvlevlDesc,
                                  FechaModificacion = a.StvlevlActivityDate,
                                  UsuarioModificacion = a.StvlevlUserId
                              }).ToListAsync();

            data.ForEach(data =>
            {
                data.Compania = company.Where(a => a.Codigo == data.Codigo).Any() ?
                                company.Where(a => a.Codigo == data.Codigo).FirstOrDefault().Compania : string.Empty;
            });

            return data;
        }

        public async Task<NivelDetail> GetDetailById(string id)
        {
            var company = await (from a in _context.Stvlevls
                                 join b in _context.Govsdavs on a.StvlevlCode equals b.GovsdavPkParenttab
                                 where b.GovsdavTableName == Constants.LevelTableName
                                 && b.GovsdavAttrName == Constants.LevelDependency
                                 && a.StvlevlCode == id
                                 select new NivelDetail
                                 {
                                     Compania = b.GovsdavValueAsChar,
                                     Codigo = a.StvlevlCode,
                                     Descripcion = a.StvlevlDesc,
                                     FechaModificacion = a.StvlevlActivityDate,
                                     UsuarioModificacion = a.StvlevlUserId
                                 }).ToListAsync();

            var data = await (from a in _context.Stvlevls 
                             join b in _context.Govsdavs on a.StvlevlCode equals b.GovsdavPkParenttab
                             where b.GovsdavTableName == Constants.LevelTableName
                             && b.GovsdavAttrName == Constants.LevelGroupPortal
                             && a.StvlevlCode == id
                              select new NivelDetail
                             {
                                 AgrupacionPortal = b.GovsdavValueAsChar,
                                 Codigo = a.StvlevlCode,
                                 Descripcion = a.StvlevlDesc,
                                 FechaModificacion = a.StvlevlActivityDate,
                                 UsuarioModificacion = a.StvlevlUserId
                             }).ToListAsync();

            data.ForEach(data =>
            {
                data.Compania = company.Where(a => a.Codigo == data.Codigo).Any() ? 
                                company.Where(a => a.Codigo == data.Codigo).FirstOrDefault().Compania : string.Empty;
            });

            return data.FirstOrDefault();
        }

        public async Task<IEnumerable<NivelDetail>> GetDetailByDivision(string division)
        {
            var company = await (from a in _context.Stvlevls
                                 join b in _context.Govsdavs on a.StvlevlCode equals b.GovsdavPkParenttab
                                 where b.GovsdavTableName == Constants.LevelTableName
                                 && b.GovsdavAttrName == Constants.LevelDependency
                                 && b.GovsdavValueAsChar == division
                                 select new NivelDetail
                                 {
                                     Compania = b.GovsdavValueAsChar,
                                     Codigo = a.StvlevlCode,
                                     Descripcion = a.StvlevlDesc,
                                     FechaModificacion = a.StvlevlActivityDate,
                                     UsuarioModificacion = a.StvlevlUserId
                                 }).ToListAsync();

            var data = await (from a in _context.Stvlevls
                              join b in _context.Govsdavs on a.StvlevlCode equals b.GovsdavPkParenttab
                              where b.GovsdavTableName == Constants.LevelTableName
                              && b.GovsdavAttrName == Constants.LevelGroupPortal
                              //&& b.GovsdavValueAsChar == division
                              select new NivelDetail
                              {
                                  AgrupacionPortal = b.GovsdavValueAsChar,
                                  Codigo = a.StvlevlCode,
                                  Descripcion = a.StvlevlDesc,
                                  FechaModificacion = a.StvlevlActivityDate,
                                  UsuarioModificacion = a.StvlevlUserId
                              }).ToListAsync();



            company.ForEach(x =>
            {
                x.AgrupacionPortal = data.Where(a => a.Codigo == x.Codigo).Any() ?
                             data.Where(a => a.Codigo == x.Codigo).FirstOrDefault().AgrupacionPortal : string.Empty;
            });

            return company;
        }
    }
}
