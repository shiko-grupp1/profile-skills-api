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

	public async Task<SkillDto> CreateAsync(Guid userId, CreateSkillDto dto)
	{
		var skill = new Domain.Entities.Skill(
			userId,
			dto.Name
		);
		var created = await repository.AddAsync(skill);
		return new SkillDto(
			created.Id,
			created.Name
		);
	}

	public async Task DeleteAsync(Guid id)
	{
		await repository.DeleteAsync( id );
	}
}
