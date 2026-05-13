using Domain.Entities;

namespace Domain.Repositories;

public interface ISkillRepository
{
	Task<IEnumerable<Skill>> GetAllByUserIdAsync(Guid userId);

	Task<Skill> AddAsync(Skill skill);
	Task DeleteAsync(Guid id);
}
