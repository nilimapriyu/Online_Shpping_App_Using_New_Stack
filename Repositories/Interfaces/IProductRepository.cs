using Online_Shpping_App_Using_New_Stack.DTOs;
using Online_Shpping_App_Using_New_Stack.Models;

namespace Online_Shpping_App_Using_New_Stack.Repositories.Interfaces
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllAsync();
        //Task<IEnumerable<Product>> GetByCategoryIdAsync(int categoryId);
        Task<IEnumerable<Product>> GetByCategoryIdAsync(int categoryId);
        Task<Product?> GetByIdAsync(int id);

        Task AddAsync(Product product);
        Task UpdateAsync(Product product);

        Task DeleteAsync(Product product);
        Task DeleteAsync(int id);
    }
}
