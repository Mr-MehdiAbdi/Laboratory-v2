using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Read connection strings from appsettings.json.
var receptionConnectionString = builder.Configuration["ReceptionConnectionString"] ?? throw new InvalidOperationException("Missing configuration: ReceptionConnectionString");
var testDefinitionConnectionString = builder.Configuration["TestDefinitionConnectionString"] ?? throw new InvalidOperationException("Missing configuration: TestDefinitionConnectionString");
var userManagementConnectionString = builder.Configuration["UserManagementConnectionString"] ?? throw new InvalidOperationException("Missing configuration: UserManagementConnectionString");

// Register the Reception database context.
builder.Services.AddDbContext<DomainModel.Reception.Models.LabratoaryReceptionContext>(
    optionsAction => { optionsAction.UseSqlServer(receptionConnectionString); }, ServiceLifetime.Scoped);

// Register the TestDefinition database context.
builder.Services.AddDbContext<DomainModel.TestDefinition.Models.LabratoaryTestDefinitionContext>(
    optionsAction => { optionsAction.UseSqlServer(testDefinitionConnectionString); }, ServiceLifetime.Scoped);

// Register the UserManagement database context.
builder.Services.AddDbContext<DomainModel.UserManagement.Models.LabratoaryUserManagementContext>(
    optionsAction => { optionsAction.UseSqlServer(userManagementConnectionString); }, ServiceLifetime.Scoped);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
