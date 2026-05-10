using FNT_CrossCutting;
using FNT_Persistence.Context;
namespace FNT_Domain.PersonaAggregates.Interface
{
    public interface IUsuarioRepository : IRepository<Persona>
    {
        Task<bool> ExistUserAD(string user);
        Task<bool> ExistEmail(string user);
    }
}
