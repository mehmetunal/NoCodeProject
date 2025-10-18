using Bogus;
using NoCodePlatform.Web.Domain.Entities;
using NoCodePlatform.Web.Domain.Enums;

namespace NoCodePlatform.Web.Infrastructure.Data
{
    /// <summary>
    /// Veritabanı seed data sınıfı
    /// </summary>
    public static class DbSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            // Eğer veri varsa seed yapma
            if (context.Projects.Any())
                return;

            // Örnek Projeler
            var projects = new List<Project>
            {
                new Project
                {
                    Name = "E-Ticaret Platformu",
                    Description = "Modern bir e-ticaret platformu geliştirme projesi",
                    UserId = "admin",
                    Status = ProjectStatus.Active,
                    CreatedDate = DateTime.UtcNow.AddDays(-30)
                },
                new Project
                {
                    Name = "Kurumsal Yönetim Paneli",
                    Description = "Şirket içi yönetim ve raporlama sistemi",
                    UserId = "admin",
                    Status = ProjectStatus.InProgress,
                    CreatedDate = DateTime.UtcNow.AddDays(-15)
                },
                new Project
                {
                    Name = "Blog ve İçerik Yönetim Sistemi",
                    Description = "SEO uyumlu blog platformu",
                    UserId = "admin",
                    Status = ProjectStatus.Completed,
                    CreatedDate = DateTime.UtcNow.AddDays(-60)
                }
            };

            await context.Projects.AddRangeAsync(projects);
            await context.SaveChangesAsync();

            // Bogus ile örnek API Endpoint'leri
            var endpointFaker = new Faker<ApiEndpoint>()
                .RuleFor(e => e.ProjectId, f => projects[0].Id)
                .RuleFor(e => e.Name, f => f.Commerce.ProductName() + " API")
                .RuleFor(e => e.Method, f => f.PickRandom<ApiHttpMethod>())
                .RuleFor(e => e.Route, f => "/api/" + f.Internet.DomainWord())
                .RuleFor(e => e.AuthenticationType, f => f.PickRandom<AuthenticationType>())
                .RuleFor(e => e.ApiKey, f => f.Random.Guid().ToString())
                .RuleFor(e => e.Version, f => "v1")
                .RuleFor(e => e.CreatedDate, f => f.Date.Past(1));

            var endpoints = endpointFaker.Generate(5);
            await context.ApiEndpoints.AddRangeAsync(endpoints);
            await context.SaveChangesAsync();

            // Örnek Validasyon Kuralları
            var validationRules = new List<ValidationRule>
            {
                new ValidationRule
                {
                    ProjectId = projects[0].Id,
                    Name = "E-posta Doğrulama",
                    DataType = ValidationDataType.Email,
                    MinLength = 5,
                    MaxLength = 100,
                    IsRequired = true,
                    Pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
                    ErrorMessage = "Geçerli bir e-posta adresi giriniz"
                },
                new ValidationRule
                {
                    ProjectId = projects[0].Id,
                    Name = "Telefon Doğrulama",
                    DataType = ValidationDataType.Phone,
                    MinLength = 10,
                    MaxLength = 15,
                    IsRequired = true,
                    Pattern = @"^[0-9]{10,15}$",
                    ErrorMessage = "Geçerli bir telefon numarası giriniz"
                },
                new ValidationRule
                {
                    ProjectId = projects[0].Id,
                    Name = "Ad Soyad Doğrulama",
                    DataType = ValidationDataType.Text,
                    MinLength = 2,
                    MaxLength = 100,
                    IsRequired = true,
                    Pattern = @"^[a-zA-ZğüşıöçĞÜŞİÖÇ\s]+$",
                    ErrorMessage = "Ad soyad sadece harf içermelidir"
                }
            };

            await context.ValidationRules.AddRangeAsync(validationRules);
            await context.SaveChangesAsync();

            // Bogus ile örnek Database Schema
            var schemaFaker = new Faker<DatabaseSchema>()
                .RuleFor(s => s.ProjectId, f => projects[0].Id)
                .RuleFor(s => s.Name, f => f.Database.Engine() + " Schema")
                .RuleFor(s => s.TablesJson, f => "[]") // Boş JSON array
                .RuleFor(s => s.ConnectionsJson, f => "[]")
                .RuleFor(s => s.CreatedDate, f => f.Date.Past(1));

            var schemas = schemaFaker.Generate(2);
            await context.DatabaseSchemas.AddRangeAsync(schemas);
            await context.SaveChangesAsync();

            Console.WriteLine("✅ Seed data başarıyla eklendi!");
            Console.WriteLine($"   - {projects.Count} Proje");
            Console.WriteLine($"   - {endpoints.Count} API Endpoint");
            Console.WriteLine($"   - {validationRules.Count} Validasyon Kuralı");
            Console.WriteLine($"   - {schemas.Count} Database Schema");
        }
    }
}

