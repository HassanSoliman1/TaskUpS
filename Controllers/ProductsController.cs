using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Infrastructure;
using System.Security.Cryptography.X509Certificates;
using TASK_UPSK.Dtos;
using TASK_UPSK.Models;

namespace TASK_UPSK.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ApiDbContext context;

        public ProductsController(ApiDbContext _context)
        {
            context = _context;
        }

        [HttpGet]

        public IActionResult GetAllProducts()
        {
            var products = context.Products.ToList();

            if (products == null || !products.Any())
            {
                return NotFound("No Products Found.");
            }

            return Ok(products);
        }



        [HttpGet("{id}")]

        public IActionResult GetById(int id)
        {
            var product = context.Products.Find(id);

            if (product == null)
            {
                return NotFound("No Products Found With This ID.");
            }

            return Ok(product);
        }


        [HttpPost]

        public IActionResult AddProduct([FromBody]ProductDTO productDTO)
        {

            var product = new Product
            {
                Name = productDTO.Name,
                Description = productDTO.Description,
                Price = productDTO.Price,
                Stock = productDTO.Stock,
                OrderId = productDTO.OrderId
            };

            context.Products.Add(product);
            context.SaveChanges();


            return Ok(product);
        }

        [HttpPut]
        public IActionResult UpdateProduct(int id , [FromBody] ProductDTO productDTO)
        {

            var product = context.Products.Find(id);

            if (product == null)
                return BadRequest("product not found");


            if(productDTO.OrderId != null)
            {
                var order = context.Orders.Find(productDTO.OrderId);

                if(order == null)
                    return NotFound($"Order with ID {productDTO.OrderId} not found.");
            }

            product.Name = productDTO.Name;
            product.Description = productDTO.Description;
            product.Price = productDTO.Price;
            product.Stock = productDTO.Stock;
            product.OrderId = productDTO.OrderId;

            context.SaveChanges();
            return Ok(product);

            
        }

        [HttpDelete("{id}")]

        public IActionResult DeleteProduct(int id)
        {
            var product = context.Products.Find(id);

            if (product == null)
                return NotFound($"product with {id} not found");

            context.Products.Remove(product);
            context.SaveChanges();

            return Ok(product);
        }


        
    }

}
