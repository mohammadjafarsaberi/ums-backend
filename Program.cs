using Microsoft.EntityFrameworkCore;
using UMS.Data;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<UniversityDbContext>(
    options => options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        o => o.MigrationsHistoryTable("__efMigrationsHistory")
).UseSnakeCaseNamingConvention());

builder.Services.Configure<RouteOptions>(options =>
{
    options.LowercaseUrls = true;
});

builder.Services.AddOpenApi();
builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "UMS API V1");

    });


    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<UniversityDbContext>();
    await db.Database.MigrateAsync();
}


app.UseHttpsRedirection();
app.MapControllers();


await app.RunAsync();

