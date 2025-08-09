using Microsoft.EntityFrameworkCore;
using BodegaMVC.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<BodegaDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("Bodega")
    )
);

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Ejecutar seeding al iniciar
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    SeedData.Initialize(services);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.Run();
