using EMS.API.Extensions;
using EMS.API.Middleware;
using EMS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ── Register Services ─────────────────────────────────────────────────────────
builder.Services.AddDatabase(builder.Configuration);
builder.Services.AddJwtAuth(builder.Configuration);
builder.Services.AddApplicationServices();
builder.Services.AddCorsPolicy();
builder.Services.AddSwaggerDocs();
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Return camelCase JSON to Angular (firstName not FirstName)
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

// ── Auto-run Migrations on Startup ───────────────────────────────────────────
// Creates DB and tables automatically if they don't exist
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
}

// ── Middleware Pipeline ───────────────────────────────────────────────────────
// Order matters here!

app.UseMiddleware<ExceptionMiddleware>(); // Must be first

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "EMS API v1");
        c.RoutePrefix = "swagger"; // Opens at /swagger
    });
}

app.UseHttpsRedirection();
app.UseCors("AllowAngular");       // Must be before Auth
app.UseAuthentication();           // Must be before Authorization
app.UseAuthorization();
app.MapControllers();

app.Run();
