global using GreenSite.Components;
global using GreenSite.Model;
global using GreenSite.Services.Authentication;
global using GreenSite.Services.CartService;
global using GreenSite.Services.CategoryService;
global using GreenSite.Services.GardenService;
global using GreenSite.Services.PlantService;
global using GreenSite.Services.OrderService;
global using GreenSite.Shared;
global using Microsoft.AspNetCore.Components.Authorization;
global using Microsoft.AspNetCore.Identity;
global using Microsoft.EntityFrameworkCore;
using Blazored.LocalStorage;
using GreenSite.Data;
using Microsoft.AspNetCore.Authentication.Cookies;
using Syncfusion.Blazor;
using System;




var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<IdentityContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<User, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequiredLength = 5;
    options.Password.RequireDigit = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
})
.AddEntityFrameworkStores<IdentityContext>()
.AddDefaultTokenProviders();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie();

builder.Services.AddSingleton<CustomAuthenticationService>();
builder.Services.AddScoped<CustomAuthenticationStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(
    sp => sp.GetRequiredService<CustomAuthenticationStateProvider>());

builder.Services.AddCascadingAuthenticationState();




// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddControllers();

builder.Services.AddScoped(sp =>
    new HttpClient { BaseAddress = new Uri("http://localhost:5246/") });

builder.Services.AddScoped<IPlantService, PlantService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<GardenService>();

builder.Services.AddDbContextFactory<DataContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddBlazoredLocalStorage();
builder.Services.AddSyncfusionBlazor();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}




app.UseHttpsRedirection();
app.UseAuthentication(); 
app.UseAuthorization(); 


app.UseAntiforgery();

using (var scope = app.Services.CreateScope())
{
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
    await GreenSite.Data.SeedUsers.SeedUser(userManager);

    // Test poprawnoœci has³a
    var user = await userManager.FindByEmailAsync("haniazipser2004@gmail.com");
    if (user != null)
    {
        var check = await userManager.CheckPasswordAsync(user, "123456");
        Console.WriteLine(check ? "Has³o prawid³owe" : "Has³o NIEPRAWID£OWE");
    }
    else
    {
        Console.WriteLine("Nie znaleziono u¿ytkownika");
    }
}
app.MapStaticAssets();


app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapControllers();

app.Run();
