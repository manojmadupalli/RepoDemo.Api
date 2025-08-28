// here in this class we are implementing the IUnitOfWork interface
// this class will help us in managing the repositories and saving changes to the database
using RepoDemo.Api.Models;
using RepoDemo.Api.Data; // Add this if AppDbContext is in this namespace
using RepoDemo.Api.Repository.Interfaces; // Add this if IGenericRepository is in this namespace
using RepoDemo.Api.Repository; // Add this if GenericRepository is in this namespace

public class UnitOfWork : IUnitOfWork // here IUnit of work is defined in previous interface
{
    private readonly AppDbContext _context;
    private IGenericRepository<Product> _products;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        _products = new GenericRepository<Product>(_context);
    }

   public IGenericRepository<Product> Products => _products;

    public async Task<int> SaveAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}