using Infrastructure.Extensions;
using Application.Interfaces;
using Application.DTOs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
	options.AddPolicy("Frontend", policy =>
	{
		policy
			.WithOrigins("http://localhost:3000", "https://localhost:3000")
			.AllowAnyHeader()
			.AllowAnyMethod();
	});
});

var app = builder.Build();

app.UseCors("Frontend");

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
		try
		{
			var skill = await service.CreateAsync(userId, dto);

			return Results.Created($"/users/{userId}/skills/{skill.Id}", skill);
		}
		catch (Exception ex)
		{
			return Results.BadRequest(ex.Message);
		}
	}
);

app.MapDelete("/skills/{id:guid}",
	async (Guid id, ISkillService service) =>
	{
		await service.DeleteAsync(id);

		return Results.NoContent();
	}
);

app.Run();