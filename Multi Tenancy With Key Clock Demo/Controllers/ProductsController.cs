

using Multi_Tenancy_With_Key_Clock_Demo.Dtos;

namespace Multi_Tenancy_With_Key_Clock_Demo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }
        [HttpGet("getproducts")]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _productService.GetAllAsync();
            return Ok(products);
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var product = await _productService.GetByIdAsync(id);
            return product == null? NotFound() : Ok(product);
        }
        [HttpPost("createproduct")]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductDto productdto)
        {
            var product = new Product
            {
                Name = productdto.Name,
                Description = productdto.Description,
                Price = productdto.Price,
                Rate = productdto.Rate
            };
            var createdProduct = await _productService.CreateAsync(product);
            return Ok(createdProduct);
        }
    }
}
