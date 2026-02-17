using RobustApi.Api.Routes;
using RobustApi.Application;
using RobustApi.Infrastructure;
using RobustApi.Infrastructure.Migrations;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add filter exceptions
//builder.Services.AddMvc(options => options.Filters.Add<ExceptionFilter>());

// Dependency Injection
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ExceptionHandlerMiddleware>();

app.UseAuthentication(); // Quem é você?
app.UseAuthorization();  // O que você pode fazer?

// Endpoints
app.RoutesEndpoints();

app.UseHttpsRedirection();

// Migrations
MigrateDatabase.Migrate(app.Services);

app.Run();

