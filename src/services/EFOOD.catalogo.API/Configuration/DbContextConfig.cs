using EFOOD.catalogo.API.Data;
using Microsoft.EntityFrameworkCore;

namespace EFOOD.catalogo.API.Configuration
{
    public static class DbContextConfig
    {

        public static WebApplicationBuilder AddDbContextConfig(this WebApplicationBuilder builder)
        {
            var connection = builder.Configuration.GetConnectionString("Default");
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(connection)
            );

            return builder;
        }
    }
}
