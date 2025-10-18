using Microsoft.EntityFrameworkCore;
using NoCodePlatform.Web.Infrastructure.Data;
using NoCodePlatform.Web.Domain.Interfaces;
using NoCodePlatform.Web.Infrastructure.Repositories;
using NoCodePlatform.Web.Application.Interfaces;
using NoCodePlatform.Web.Application.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Database Context
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => sqlOptions.EnableRetryOnFailure()
    ));

// Repositories
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<IApiEndpointRepository, ApiEndpointRepository>();
builder.Services.AddScoped<IValidationRuleRepository, ValidationRuleRepository>();

// Services
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<IApiEndpointService, ApiEndpointService>();
builder.Services.AddScoped<IValidationRuleService, ValidationRuleService>();
builder.Services.AddScoped<IDiagramService, DiagramService>();

var app = builder.Build();

// Seed Data - İlk çalıştırmada örnek veriler ekle
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        await DbSeeder.SeedAsync(context);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Seed data eklenirken bir hata oluştu.");
    }
}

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
