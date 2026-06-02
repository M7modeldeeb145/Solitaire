using Solitaire.Domain.Entities;

namespace Solitaire.Domain.Interfaces
{
    public interface IUnitOfWork
    {
        IGenericRepository<T> Repository<T>() where T : MainBaseEntity; 
        Task<bool> SaveAsync();
    }
}
