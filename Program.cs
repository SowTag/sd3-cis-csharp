using DotNetEnv;
using cis_csharp.Data;
using cis_csharp.Services;
using Microsoft.EntityFrameworkCore;

Env.Load();

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();

var mysqlUser = Environment.GetEnvironmentVariable("DB_USER");
var mysqlPass = Environment.GetEnvironmentVariable("DB_PASS");
var mysqlHost = Environment.GetEnvironmentVariable("DB_HOST");
var mysqlPort = Environment.GetEnvironmentVariable("DB_PORT");
var mysqlDb = Environment.GetEnvironmentVariable("DB_NAME");

string mysqlConnectionString = builder.Configuration.GetConnectionString("MySQLConnectionString") ??
    $"Server={mysqlHost};Port={mysqlPort};Database={mysqlDb};Uid={mysqlUser};Pwd={mysqlPass};";

builder.Services.AddDbContext<MySqlDbContext>(options =>
    options.UseMySql(mysqlConnectionString, ServerVersion.AutoDetect(mysqlConnectionString))
);

builder.Services.AddHttpClient<ITokenValidationService, TokenValidationService>();
builder.Services.AddScoped<ITopicService, TopicService>();
builder.Services.AddControllers();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<MySqlDbContext>();
    dbContext.Database.Migrate();
}

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();