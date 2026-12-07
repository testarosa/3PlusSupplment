using Microsoft.EntityFrameworkCore;
using PlusWebApi.Data;

var builder = WebApplication.CreateBuilder(args);
var portalSettingsPath = builder.Configuration["PortalDeployment:SettingsPath"];
if (!string.IsNullOrWhiteSpace(portalSettingsPath))
    builder.Configuration.AddJsonFile(portalSettingsPath, optional: false, reloadOnChange: false);

var plusDatabaseConnection = builder.Configuration.GetConnectionString("PlusDatabase");
if (string.IsNullOrWhiteSpace(plusDatabaseConnection))
{
    throw new InvalidOperationException(
        "Connection string 'PlusDatabase' was not found. Configure it with .NET User Secrets or an environment variable.");
}

builder.Services.AddControllers();
builder.Services.AddDbContext<PlusDbContext>(options =>
    options.UseSqlServer(
        plusDatabaseConnection,
        sqlServer => sqlServer.UseCompatibilityLevel(100)));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
app.MapGet("/health/database", async (PlusDbContext dbContext, CancellationToken cancellationToken) =>
    await dbContext.Database.CanConnectAsync(cancellationToken)
        ? Results.Ok(new { status = "healthy", database = "PLUS" })
        : Results.Problem(
            title: "Database connection failed",
            statusCode: StatusCodes.Status503ServiceUnavailable));

app.Run();
