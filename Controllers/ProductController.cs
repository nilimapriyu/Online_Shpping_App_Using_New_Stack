using Microsoft.AspNetCore.Mvc;
using Online_Shpping_App_Using_New_Stack.DTOs;
using Online_Shpping_App_Using_New_Stack.Services.Interfaces;


namespace Online_Shpping_App_Using_New_Stack.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductController(IProductService service)
        {
            _service = service;
        }

        // GET: api/Product
        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            return Ok(await _service.GetAllAsync());
        }

        // GET: api/Product/category/3
        [HttpGet("category/{categoryId:int}")]
        public async Task<IActionResult> GetByCategoryId(int categoryId)
        {
            return Ok(await _service.GetByCategoryIdAsync(categoryId));
        }

        // GET: api/Product/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] CreateProductDto dto)
        {
            await _service.CreateAsync(dto);
            return Ok(new { message = "Product Created Successfully" });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return Ok("Product Deleted Successfully");
        }
    }

}
