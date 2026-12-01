using MerchShop.Models;
using Microsoft.EntityFrameworkCore;

namespace MerchShop.Repositories;

public abstract class BaseRepository<T>(ApiDbContext context) : IRepository<T> where T : class
{
    public async Task<ICollection<T>> GetAll()
    {
        return await context.Set<T>().ToListAsync();
    }

    public async Task<T?> GetById(uint id)
    {
        return await context.Set<T>().FindAsync(id);
    }

    public void Add(T entity)
    {
        context.Set<T>().Add(entity);
    }

    public void Delete(T entity)
    {
         context.Set<T>().Remove(entity);
    }

    public async Task  SaveChangesAsync()
    {
        await context.SaveChangesAsync();
    }
}