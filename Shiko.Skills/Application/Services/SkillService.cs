using Application.DTOs;
using Application.Interfaces;
using Domain.Repositories;

namespace Application.Services;

public class SkillService(ISkillRepository repository) : ISkillService
{
	public async Task<IEnumerable<SkillDto>> GetAllByUserIdAsync(Guid userId)
	{
		var skills = await repository.GetAllByUserIdAsync(userId);

		return skills.Select(x => new SkillDto(
			x.Id,
			x.Name
		));
	}
}
