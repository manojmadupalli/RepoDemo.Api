// This file contains the implementation of the generic repository pattern
// It provides a set of methods for performing CRUD operations on entities of type T
// This implementation is based on the Entity Framework Core
// it acts as a bridge between the application and the database,allowing for seamless data access and manipulation

using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using RepoDemo.Api.Data;
using RepoDemo.Api.Repository.Interfaces; // Add this if IGenericRepository is in this namespace
namespace RepoDemo.Api.Repository
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
        // ABOVE CLASS IMPLEMENTS THE IGenericRepository INTERFACE defined by us for <T>
        // in this class, we provide the implementation for all the methods defined in the interface. so that these methods can be used for type T
        // so that these methods are used for type T
        // here all methods are implemented using _dbSet field, which represents the collection of entities in the database
    {
    
        private readonly AppDbContext _context;
        private readonly DbSet<T> _dbSet;

        public GenericRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await GetByIdAsync(id);
            if (entity != null)
            {
                _dbSet.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.Where(predicate).ToListAsync();
        }
    }
}