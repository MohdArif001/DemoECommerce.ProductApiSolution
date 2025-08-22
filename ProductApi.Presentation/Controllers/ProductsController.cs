using Azure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductApiApplication.DTOs;
using ProductApiApplication.DTOs.Conversions;
using ProductApiApplication.Interfaces;

namespace ProductApi.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class ProductsController(IProduct productInterface) : ControllerBase
    {
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<ProductDTO>>>GetProduct()
        {
            // GET ALL PRODUCTS FROM REPO
            var product = await productInterface.GetAllAsync();
            if (!product.Any())
                return NotFound("No product detected on the database");

            //CONVERT DATA FROM ENTITY TO DTO
            var (_, list) = ProductConversions.FromEntity(null!, product);
            return list!.Any() ? Ok(list) : BadRequest("No prodct found");

        }
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProductDTO>> GetProduct(int id)
        {

            // GET SINGLE PRODUCT FROM REPO
            var product = await productInterface.FindByIdAsync(id);
            if (product is null)
                return NotFound("Product requested not found");

            // CONVERT FROM ENTITY TO DTO AND RETURN
            var (_product, _) = ProductConversions.FromEntity(product , null!);
            return _product is not null ? Ok(product) : NotFound("Product not found");
        }
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Response>> CreateProduct(ProductDTO product)
        {
            // CHECK MODEL STATE IS ALL DATA ANNOTATIONS ARE PASSED
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // CONVERT TO ENTITY
            var getEntity = ProductConversions.ToEntity(product);
            var response = await productInterface.CreateAsync(getEntity);
            return response.Flag is true? Ok(response) : BadRequest(response);
        }
        [HttpPut]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Response>> UpdateProduct(ProductDTO product)
        {
            // CHECK MODEL STATE IS ALL DATA ANNOTATION PASSED
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // CONVERT TO ENTITY
            var getEntity = ProductConversions.ToEntity(product);
            var response = await productInterface.UpdateAsync(getEntity);
            return response.Flag is true ? Ok(response) : BadRequest(response);
        }
        [HttpDelete]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Response>> DeleteProduct( ProductDTO product)
        {
            //  CONVERT TO ENTITY
            var getEntity = ProductConversions.ToEntity(product);
            var response = await productInterface.DeleteAsync(getEntity);
            return response.Flag is true ? Ok(response) : BadRequest(response);
        }
    }
}
