using Online_Shpping_App_Using_New_Stack.DTOs;
using Online_Shpping_App_Using_New_Stack.Models;

namespace Online_Shpping_App_Using_New_Stack.Services.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetAllAsync();
        Task<IEnumerable<ProductDto>> GetByCategoryIdAsync(int categoryId);
        Task<ProductDto> GetByIdAsync(int id);
        Task CreateAsync(CreateProductDto dto);
        Task DeleteAsync(int id);

    }
}
