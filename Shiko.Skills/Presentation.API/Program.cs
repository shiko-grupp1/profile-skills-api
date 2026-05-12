using Infrastructure.Extensions;
using Application.Interfaces;
using Application.DTOs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();


if (app.Environment.IsDevelopment())
{
	app.MapOpenApi();
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();


app.MapGet("/users/{userId:guid}/skills",
	async (Guid userId, ISkillService service) =>
	{
		var skills = await service.GetAllByUserIdAsync(userId);

		return Results.Ok(skills);
	}
);

app.MapPost("/users/{userId:guid}/skills",
	async (Guid userId, CreateSkillDto dto, ISkillService service) =>
	{
		var skill = await service.CreateAsync(userId, dto);
		return Results.Created($"/users/{userId}/skills/{skill.Id}", skill);
	}
);

app.Run();