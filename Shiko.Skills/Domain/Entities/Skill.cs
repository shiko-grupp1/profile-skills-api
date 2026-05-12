namespace Domain.Entities;

public class Skill
{
	public Guid Id { get; private set; }

	public Guid UserId { get; private set; }

	public string Name { get; private set; } = null!;

	private Skill() { }

	public Skill(Guid userId, string name)
	{
		Id = Guid.NewGuid();
		UserId = userId;
		Name = name;
	}

	public Skill(Guid id, Guid userId, string name) 
	{
		Id = id;
		UserId = userId;
		Name = name;
	}
}