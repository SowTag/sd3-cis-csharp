using DotNetEnv;
using cis_csharp.Data;
using cis_csharp.Services;
using cis_csharp.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;

Env.Load();

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();

// Configuración de la base de datos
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

builder.Services.AddAuthentication("ExternalApiAuth")
    .AddScheme<AuthenticationSchemeOptions, ExternalApiAuthenticationHandler>("ExternalApiAuth", options => { });

builder.Services.AddAuthorization();

builder.Services.AddHttpClient<ExternalApiAuthenticationHandler>((provider, client) =>
{
    var configuration = provider.GetRequiredService<IConfiguration>();
    client.BaseAddress = new Uri(configuration["AuthApi:BaseUrl"] ?? "https://localhost:7000/");
});

builder.Services.AddScoped<ITopicService, TopicService>();
builder.Services.AddScoped<IIdeaService, IdeaService>();
builder.Services.AddScoped<IVoteService, VoteService>();
builder.Services.AddControllers();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<MySqlDbContext>();
    dbContext.Database.Migrate();
}

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

// ✅ MIDDLEWARE EN ORDEN CORRECTO
app.UseRouting();
app.UseAuthentication(); // ← PRIMERO
app.UseAuthorization();  // ← DESPUÉS
app.MapControllers();

app.Run();