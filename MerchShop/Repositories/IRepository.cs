using MerchShop.Models;

namespace MerchShop.Repositories;

public interface IRepository<T> where T : class
{
    public Task<ICollection<T>> GetAll();
    public Task<T?> GetById(uint id);
    public void Add(T entity);
    public void Delete(T entity);
    public Task SaveChangesAsync();
}