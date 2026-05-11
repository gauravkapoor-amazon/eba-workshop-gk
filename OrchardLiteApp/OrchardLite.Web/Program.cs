using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OrchardLite.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Bind to all interfaces on port 80
builder.WebHost.UseUrls("http://0.0.0.0:80");

// --- Service registrations (migrated from Startup.ConfigureServices) ---
builder.Services.AddControllersWithViews();
//Added Services

var app = builder.Build();

// --- Database initialization (migrated from Startup.Configure) ---
var dbInitializer = new DatabaseInitializer(app.Configuration);
dbInitializer.Initialize();

// --- Middleware pipeline (migrated from Startup.Configure) ---
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

//Added Middleware

app.UseRouting();

app.UseAuthorization();

// --- Routing configuration (migrated from Startup.Configure UseEndpoints) ---
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
