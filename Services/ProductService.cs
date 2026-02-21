using Online_Shpping_App_Using_New_Stack.DTOs;
using Online_Shpping_App_Using_New_Stack.Models;
using Online_Shpping_App_Using_New_Stack.Repositories.Interfaces;
using Online_Shpping_App_Using_New_Stack.Services.Interfaces;

namespace Online_Shpping_App_Using_New_Stack.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<ProductDto>> GetAllAsync()
        {
            var products = await _repository.GetAllAsync();
            return products.Select(MapToDto);
        }

        public async Task<ProductDto?> GetByIdAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id);
            return product == null ? null : MapToDto(product);
        }

        public async Task<IEnumerable<ProductDto>> GetByCategoryIdAsync(int categoryId)
        {
            var products = await _repository.GetByCategoryIdAsync(categoryId);

            return products.Select(MapToDto);
        }

        public async Task CreateAsync(CreateProductDto dto)
        {
            var product = new Product
            {
                Name = dto.Name,
                Price = dto.Price,
                Description = dto.Description,
                StockQuantity = dto.StockQuantity
            };

            if (dto.ImageFile != null)
            {
                product.ImageUrl = await SaveImageAsync(dto.ImageFile);
            }

            await _repository.AddAsync(product);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        // ------------------------
        // Private Helper Methods
        // ------------------------

        private static ProductDto MapToDto(Product product)
        {
            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                ImageUrl = product.ImageUrl,
                Description = product.Description,
               //CategoryId = product.CategoryId
            };
        }

        private async Task<string> SaveImageAsync(IFormFile imageFile)
        {
            string uploadsFolder = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot/images"
            );

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            string uniqueFileName = Guid.NewGuid() +
                                    Path.GetExtension(imageFile.FileName);

            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await imageFile.CopyToAsync(stream);

            return "/images/" + uniqueFileName;
        }
    }
}