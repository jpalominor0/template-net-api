using FNT_CrossCutting;

namespace FNT_Domain.MatriculaAggregates.Interface
{
    public interface IMatriculaRepository : IRepository<DetalleMatricula>
    {
        Task<IEnumerable<DetalleMatricula>> GetDetalleMatriculaPorPidm(int pidm);
        Task<IEnumerable<DetalleMatricula>> GetDetalleMatriculaPorPidmPeriodo(int pidm, string periodo);
        Task<Response<bool>> RegistrarMatricula(string process, string pidm, string program, string termCode, string crn);
        Task<Response<bool>> TrasladoCRN(string termorigin, string pidm, string crnorigin, string termfinal, string crnfinal);
        Task<Response<bool>> EliminaMatricula(string term, string pidm, string crn);
    }
}
