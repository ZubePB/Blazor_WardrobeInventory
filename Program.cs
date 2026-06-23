using WardrobeInventory.Data;
using WardrobeInventory.Database;
using WardrobeInventory.Models;
using WardrobeInventory.Repositories;
using WardrobeInventory.Services;

var builder = WebApplication.CreateBuilder(args);
// REAL APP//
// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddSingleton<WeatherForecastService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddDbContext<WardrobeContext>();
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("http://localhost:5076") });

builder.Services.AddTransient<IRepository<Cloth>, ClothRepository>();
builder.Services.AddTransient<IService<Cloth>, ClothService>();

builder.Services.AddTransient<IRepository<Category>, CategoryRepository>();
builder.Services.AddTransient<IService<Category>, CategoryService>();

builder.Services.AddTransient<IRepository<Set>, SetRepository>();
builder.Services.AddTransient<IService<Set>, SetService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.MapControllerRoute(
    name: "default",
    pattern: "api/{controller=Cloth}/{action=GetAll}/{id?}");

app.UseHttpMethodOverride();

app.Run();
