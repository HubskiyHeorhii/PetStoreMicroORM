using PetStoreMicroORM.Models;

namespace PetStoreMicroORM.Repositories;

public interface IRepository<T> where T : class, IEntity
{
    IEnumerable<T> GetAll();

    T? GetById(int id);

    int Create(T entity);

    bool Update(T entity);

    bool Delete(int id);
}