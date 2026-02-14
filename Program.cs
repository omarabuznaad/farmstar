using Audit360Pro.Services.Implements;
using FarmStar.Data;
using FarmStar.Models;
using HolixCMSDynamic.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<ISharedRepository<Goverate>, SharedRepository<Goverate>>();
builder.Services.AddScoped<ISharedRepository<Region>, SharedRepository<Region>>();
builder.Services.AddScoped<ISharedRepository<Item>, SharedRepository<Item>>();
builder.Services.AddScoped<ISharedRepository<Service>, SharedRepository<Service>>();
builder.Services.AddScoped<ISharedRepository<Time>, SharedRepository<Time>>();
builder.Services.AddScoped<ISharedRepository<TimesItems>, SharedRepository<TimesItems>>();
builder.Services.AddScoped<ISharedRepository<User>, SharedRepository<User>>();
builder.Services.AddScoped<ISharedRepository<Booking>, SharedRepository<Booking>>();

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddControllersWithViews();

builder.Services.AddSession();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseSession();

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

app.Run();
