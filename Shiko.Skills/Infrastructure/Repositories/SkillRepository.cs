using Domain.Repositories;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Entities;

namespace Infrastructure.Repositories;
public class SkillRepository(SkillsDbContext context)
	: ISkillRepository
{
	public async Task<IEnumerable<Skill>> GetAllByUserIdAsync(Guid userId)
	{
		var entities = await context.Skills
			.Where(x => x.UserId == userId)
			.ToListAsync();

		return entities.Select(x => new Skill(
		    x.Id,
			x.UserId,
			x.Name
		));
	}

	public async Task<Skill> AddAsync(Skill skill)
	{
		var entity = new SkillEntity
		{
			Id = skill.Id,
			UserId = skill.UserId,
			Name = skill.Name
		};

		context.Skills.Add(entity);
		await context.SaveChangesAsync();

		return new Skill(entity.Id, entity.UserId, entity.Name);
	}

	public async Task DeleteAsync(Guid id)
	{
		var entity = await context.Skills
			.FirstOrDefaultAsync(x => x.Id == id);

		if (entity is null)
			return;

		context.Skills.Remove(entity);
		await context.SaveChangesAsync();
		
	}
}