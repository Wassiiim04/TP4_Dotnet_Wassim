using DotnetTP;
using DotnetTP.Models;
using DotnetTP.Services;
using DotnetTP.Settings;
using Microsoft.EntityFrameworkCore;
using TP4_Dotnet.Repositories;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<RentalService>();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
options.UseSqlServer(
builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IMovieService, MovieService>();
//repo
builder.Services.AddScoped<IGenericRepository<Genre>, GenericRepository<Genre, ApplicationDbContext>>();
builder.Services.AddScoped<IGenericRepository<Customer>, GenericRepository<Customer, RentalDbContext>>();
builder.Services.AddScoped<IGenericRepository<MembershipType>, GenericRepository<MembershipType, RentalDbContext>>();
builder.Services.AddScoped<IGenericRepository<Rental>, GenericRepository<Rental, RentalDbContext>>();
builder.Services.AddScoped<IMovieRepository, MovieRepository>();
builder.Services.AddScoped<IGenericRepository<Movie>>(sp => sp.GetRequiredService<IMovieRepository>());
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
//mongodb
builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection("MongoDbSettings"));

builder.Services.AddSingleton<IReviewRepository, ReviewRepository>();

builder.Services.AddDbContext<RentalDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection2")));
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
