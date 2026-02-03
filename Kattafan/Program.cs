using Microsoft.EntityFrameworkCore;
using CatImageApi.Data;

var builder = WebApplication.CreateBuilder(args);

// Registrera DbContext med SQLite databas
builder.Services.AddDbContext<CatDbContext>(options =>
    options.UseSqlite("Data Source=cats.db"));

//Låt detta vara kvar! Utan denna inställning kommer inte websidan att få access till API:et.
// Läs mer här: https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Lägg till controller-tjänster
builder.Services.AddControllers();

var app = builder.Build();

// Skapa och seed databasen om den inte finns
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<CatDbContext>();
    context.Database.EnsureCreated(); // Skapar databasen och kör seed data
}

// Denna hör ihop med CORS-inställningen ovan
app.UseCors();

// Aktivera servering av statiska filer (HTML, CSS, JS)
app.UseDefaultFiles();
app.UseStaticFiles();

//Ni ska inte skriva era endpoints här i Program.cs utan i separata controllers, så använd denna:
app.MapControllers();

app.Run();