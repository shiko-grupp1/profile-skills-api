using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class SkillsDbContext(DbContextOptions<SkillsDbContext> options)
	: DbContext(options)
{
	public DbSet<SkillEntity> Skills => Set<SkillEntity>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<SkillEntity>(entity =>
		{
			entity.HasKey(x => x.Id);

			entity.Property(x => x.Name)
				.IsRequired()
				.HasMaxLength(100);
		});
	}
}