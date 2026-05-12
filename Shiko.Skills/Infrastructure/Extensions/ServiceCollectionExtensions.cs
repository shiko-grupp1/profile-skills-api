using Domain.Repositories;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
	public static IServiceCollection AddInfrastructure(
		this IServiceCollection services,
		IConfiguration configuration)
	{
		services.AddDbContext<SkillsDbContext>(options =>
			options.UseSqlServer(
				configuration.GetConnectionString("DefaultConnection")));

		services.AddScoped<ISkillRepository, SkillRepository>();

		return services;
	}
}
