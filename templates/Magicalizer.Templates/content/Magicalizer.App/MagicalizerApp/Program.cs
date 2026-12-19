using System.Text.Json;
using FluentValidation;
using Magicalizer.Extensions;
using MagicalizerApp;
using MagicalizerApp.Data.Entities;
using Microsoft.EntityFrameworkCore;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// The database is SQLite, so the app runs without any setup. SQLite doesn't sort the decimals and lower the non-ASCII
// letters correctly without the interceptor. Another database is set here and in the project (e.g. "UseNpgsql" of
// "Npgsql.EntityFrameworkCore.PostgreSQL" or "UseSqlServer" of "Microsoft.EntityFrameworkCore.SqlServer", without the
// interceptor).
builder.Services.AddDbContext<DbContext, AppDbContext>(options => {
  options.UseSqlite(builder.Configuration.GetConnectionString("Default")).AddInterceptors(new SqliteCompatibilityInterceptor());
});

// Each DTO marked with [Magicalized] (see the "Dto" folder) gets the standard REST API.
builder.Services.AddMagicalizer();

// The API is described by OpenAPI at "/openapi/v1.json".
builder.Services.AddOpenApi();
builder.Services.AddScoped<DataSeeder>();

// The property names in the validation errors are in camel case, as in JSON.
ValidatorOptions.Global.PropertyNameResolver = (type, memberInfo, expression) => {
  if (memberInfo == null) return null;

  return JsonNamingPolicy.CamelCase.ConvertName(memberInfo.Name);
};

WebApplication webApplication = builder.Build();

// The database and the sample data are created on the first start. With the migrations (in production) the database
// is created by them instead, and the seeder can be removed.
using (IServiceScope scope = webApplication.Services.CreateScope())
{
  await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreatedAsync();
  await scope.ServiceProvider.GetRequiredService<DataSeeder>().SeedAsync();
}

webApplication.UseMagicalizer();
webApplication.MapOpenApi();
webApplication.Run();
