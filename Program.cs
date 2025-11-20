using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SportClub.Data;
using SportClub.Models.Identity;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<SportClubContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SportClubContext") ?? throw new InvalidOperationException("Connection string 'SportClubContext' not found.")));


builder.Services.AddIdentity<User, IdentityRole>()
    .AddEntityFrameworkStores<SportClubContext>()
    .AddDefaultTokenProviders();

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting(); 

app.UseAuthentication(); 
app.UseAuthorization(); 

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        await DbInitializer.InitializeAsync(services);
    }
    catch (Exception ex)
    {
        Console.WriteLine("Błąd podczas seedowania: " + ex);
        throw;
    }
}

app.Run();