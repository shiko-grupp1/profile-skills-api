using Domain.Entities;

namespace Domain.Repositories;

public interface ISkillRepository
{
	Task<IEnumerable<Skill>> GetAllByUserIdAsync(Guid userId);
}
