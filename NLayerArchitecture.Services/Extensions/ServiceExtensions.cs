using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NLayerArchitecture.Services.Products;

namespace NLayerArchitecture.Services.Extensions;
public static class ServiceExtensions
{
	public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
	{
		services.AddScoped<IProductService, ProductService>();
		return services;
	}
}
