using Microsoft.Extensions.DependencyInjection;

namespace HotelBediaX.API.Cors
{
    public static class CorsExtensions
    {
        public static IServiceCollection AddLocalCors(this IServiceCollection services, string[]? additionalOrigins = null)
        {
            var origins = new List<string> { "http://localhost:5173", "http://localhost:5174" };
            if (additionalOrigins != null) origins.AddRange(additionalOrigins);

            services.AddCors(options =>
            {
                options.AddPolicy("LocalDev", policy =>
                {
                    policy.WithOrigins(origins.ToArray())
                          .AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowCredentials();
                });
            });

            return services;
        }
    }
}



