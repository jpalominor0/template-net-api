using FNT_CrossCutting;
using FNT_Persistence.Context;

namespace FNT_Domain.PersonaAggregates.Interface
{
    public interface IPersonaRepository : IRepository<TblPersona>
    {
        Task<Persona> GetPersonByDNI(string dni);
        Task<Persona> GetPersonByPidm(int pidm);
        Task<Persona> GetPersonById(string personid);
        Task<Response<PersonaBaseResult>> AddPerson(PersonaBase persona);
        Task<IEnumerable<Persona>> GetPersonByPidms(IEnumerable<int> pidms);
        Task<GenericRecordsPagination<Persona>> GetPersonByNombre(int start, int numberitems, string nombre);
        Task<GenericRecordsPagination<Persona>> GetPersonByApellidoPaterno(int start, int numberitems, string appaterno);
        Task<GenericRecordsPagination<Persona>> GetPersonByApellidoMaterno(int start, int numberitems, string apmaterno);
        Task<GenericRecordsPagination<Persona>> GetPersonByApellidoPaternoyMaterno(int start, int numberitems, string appaterno, string apmaterno);
        Task<GenericRecordsPagination<Persona>> GetPersonByNombreyApellidoPaterno(int start, int numberitems, string nombre, string appaterno);
        Task<GenericRecordsPagination<Persona>> GetPersonByNombreyApellidoMaterno(int start, int numberitems, string nombre, string apmaterno);
        Task<GenericRecordsPagination<Persona>> GetPersonByNombreyApellidos(int start, int numberitems, string nombre, string appaterno, string apmaterno);
        Task<long> ValidatePersonByDNIDocumentTypeAndCountry(string documenttype, string dni, string countrycode);
    }
}
