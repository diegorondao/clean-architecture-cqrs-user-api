using Domain.ValueObjects;

namespace Domain.Interfaces;

public interface IRepository<T>
{
    public Task<T> FindByUuid(Uuid uuid);

    public Task<T> Save(T entity);

    public Task<bool> Delete(Uuid uuid);
}
