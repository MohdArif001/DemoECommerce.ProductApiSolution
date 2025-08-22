using eCommerce.SharedLibrary.DepedencyInjection;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProductApi.Infrastructure.Data;
using ProductApi.Infrastructure.Repositories;
using ProductApiApplication.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductApi.Infrastructure.DependencyInjection
{
    public static class ServiceContainer
    {
        public static IServiceCollection AddInfrastructureService
            (this IServiceCollection servicea , IConfiguration config)
        {
            // ADD DATABASE CONECTIVITY
            //ADD AUTHENTICATION SCHEME

            SharedServiceContainer.AddSharedService<ProductDbContext>
                (servicea, config, config["MySerilog:FileName"]!);

            //ADD DEPEDENCY INJECTION (DI)
            servicea.AddScoped<IProduct , ProductRepository>(); 
            return servicea;
        }
        public static IApplicationBuilder UseIntrastructurePolicy(this IApplicationBuilder app)
        {
            //REGISTER MIDDLEWARE SUCH AS :
            //GLOBAL EXCEPTION: HANDLE EXTERNAL ERRORS.
            // LISTEN TO ONLY API GATEWAY : BLOCK ALL OUSIDER CALLS ;
            SharedServiceContainer.UseSharedPolicies(app); 
            return app;

        }
    }
}
