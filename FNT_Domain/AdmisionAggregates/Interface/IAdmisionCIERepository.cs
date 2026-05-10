
using FNT_CrossCutting;

namespace FNT_Domain.AdmisionAggregates.Interface
{
    public interface IAdmisionCIERepository : IRepository<AdmisionCIC>
    {
        Task<Response<bool>> AdmisionCieCIC(long pidm, string periodo, DateTime NRCInicio, string CodigoAdmision, string Major, string Programa, string Campus, string Departamento, string Nivel, int Prioridad);
    }
}
