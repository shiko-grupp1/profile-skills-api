using Application.DTOs;

namespace Application.Interfaces;

public interface ISkillService
{
	Task<IEnumerable<SkillDto>> GetAllByUserIdAsync(Guid userId);

	Task<SkillDto> CreateAsync(Guid userId, CreateSkillDto dto);
	Task DeleteAsync(Guid id);
}
