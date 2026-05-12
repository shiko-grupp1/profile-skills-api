using Domain.Repositories;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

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
}
