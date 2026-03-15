
using Microsoft.EntityFrameworkCore;
using EventEase.Data;
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Database connection
builder.Services.AddDbContext<EventEaseContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Apply pending EF Core migrations at startup (development convenience).
using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    var db = scope.ServiceProvider.GetRequiredService<EventEaseContext>();

    try
    {
        logger.LogInformation("Applying EF Core migrations...");
        db.Database.Migrate();
        logger.LogInformation("Migrations applied successfully.");
    }
    catch (Exception ex)
    {
        // Helpful logging for root-cause investigation; fallback only for development convenience.
        logger.LogError(ex, "Database migration failed. Attempting EnsureCreated() as a fallback (development only).");
        try
        {
            if (db.Database.EnsureCreated())
            {
                logger.LogInformation("Database created via EnsureCreated().");
            }
            else
            {
                logger.LogWarning("EnsureCreated() returned false — the database exists but may be missing tables.");
            }
        }
        catch (Exception e2)
        {
            logger.LogError(e2, "EnsureCreated() also failed. Failing startup.");
            throw; // fail fast if both migration and EnsureCreated fail
        }
    }
}

// Configure middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();