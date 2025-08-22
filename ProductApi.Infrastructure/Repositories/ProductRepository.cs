using eCommerce.SharedLibrary.Interface;
using eCommerce.SharedLibrary.Logs;
using eCommerce.SharedLibrary.Responses;
using Microsoft.EntityFrameworkCore;
using ProductApi.Domain.Entities;
using ProductApi.Infrastructure.Data;
using ProductApiApplication.Interfaces;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ProductApi.Infrastructure.Repositories
{
    internal class ProductRepository(ProductDbContext context) : IProduct
    {
        public async Task<Response> CreateAsync(Product entity)
        {
            try
            {
                // CHECK IF THE PRODUCT ALREADY EXIST 
                var getProduct = await GetByAsync(_ => _.Name!.Equals(entity.Name));
                if (getProduct is not null && !string.IsNullOrEmpty(getProduct.Name))
                    return new Response(false, $"{entity.Name} Already exist");

                var currentEntity = context.Products.Add(entity).Entity;
                await context.SaveChangesAsync();
                if (currentEntity is not null && currentEntity.Id > 0)
                    return new Response(true, $"{entity.Name} Added to database successfully");
                else
                {
                    return new Response(false, $"Error occurred while adding {entity.Name}");
                }


            }
            catch (Exception ex)
            {
                // LOG THE ORIGINAL EXCEPTION
                LogException.LogExceptions(ex);

                //  DIAPLAY SCARY-FREE MESSAGE TO HE CLINT 
                return new Response(false, "Error occurred while adding product");
            }
        }

        public async Task<Response> DeleteAsync(Product entity)
        {
            try
            {
                var product = await FindByIdAsync(entity.Id);
                if (product is not null)
                    return new Response(false , $"{entity.Name} Not found");

                context.Products.Remove(product);
                await context.SaveChangesAsync();
                return new Response(true,$"{entity.Name} Deleted successfully");

            }
            catch (Exception ex)
            {
                // LOG THE ORIGINAL EXCEPTION
                LogException.LogExceptions(ex);

                //  DIAPLAY SCARY-FREE MESSAGE TO HE CLINT 
                return new Response(false, "Error occurred deleting product");
            }
        }

        public async Task<Product> FindByIdAsync(int Id)
        {
            try
            {
                var product = await context.Products.FindAsync(Id);
                return product is not null ? product : null!;

            }
            catch (Exception ex)
            {
                // LOG THE ORIGINAL EXCEPTION
                LogException.LogExceptions(ex);

                //  DIAPLAY SCARY-FREE MESSAGE TO HE CLINT 
                throw new Exception("Error occurred retrieving product");
            }
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            try
            {
                var products = await context.Products.AsNoTracking().ToArrayAsync();
                return products is not null ? products : null!;
            }
            catch (Exception ex)
            {
                // LOG THE ORIGINAL EXCEPTION
                LogException.LogExceptions(ex);

                //  DIAPLAY SCARY-FREE MESSAGE TO HE CLINT 
                throw new Exception("Error occurred retrieving product");
            }
        }

        public async Task<Product> GetByAsync(Expression<Func<Product, bool>> predicate)
        {
            try
            {
                var product = await context.Products.Where(predicate).FirstOrDefaultAsync()!;
                return product is not null ? product : null!;
            }
            catch (Exception ex)
            {
                // LOG THE ORIGINAL EXCEPTION
                LogException.LogExceptions(ex);

                //  DIAPLAY SCARY-FREE MESSAGE TO HE CLINT 
                throw new Exception("Error occurred retrieving product");
            }
        }

        public async Task<Response> UpdateAsync(Product entity)
        {
            try
            {
                var product = await FindByIdAsync(entity.Id);
                if (product is null)
                    return new Response(false, $"{entity.Name} Not found");

                context.Entry(product).State = EntityState.Detached;
                context.Products.Update(entity);
                return new Response(true, $"{entity.Name} Updated Successfully");
            }
            catch (Exception ex)
            {
                // LOG THE ORIGINAL EXCEPTION
                LogException.LogExceptions(ex);

                //  DIAPLAY SCARY-FREE MESSAGE TO HE CLINT 
                return new Response(false,"Error occurred retrieving product");
            }
        }
    }
}
