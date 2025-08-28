//IUnitofWork is used here to group related operations into a single transaction
//ex: saving changes to multiple entities in a single database transaction
//ex: committing all changes or rolling back in case of an error
// So, UnitOfWork is responsible for coordinating the work of multiple repositories by providing a single
// interface for saving changes.
using RepoDemo.Api.Models;
using RepoDemo.Api.Repository.Interfaces; // Add this if IGenericRepository is in this namespace

public interface IUnitOfWork : IDisposable
{
       IGenericRepository<Product> Products { get; } // here products is a repository for product entities and we can define other repositories in a similar manner
    // Add other repositories as needed
    
    Task<int> SaveAsync(); // this method will help us in saving the changes made to the entities in the database
}