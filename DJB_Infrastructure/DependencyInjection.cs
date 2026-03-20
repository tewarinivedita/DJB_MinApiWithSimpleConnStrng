using DJB_Core.Interfaces;
using DJB_Infrastructure.Data;
using DJB_Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DJB_Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureDI(this IServiceCollection services,IConfiguration configuration) 
        {
            services.AddDbContext<DataBaseContext>(options => options.UseSqlServer(configuration.GetConnectionString("default")));
            services.AddScoped<IProductRepository, ProductRepository>();
            return services;
        }
    }
}
