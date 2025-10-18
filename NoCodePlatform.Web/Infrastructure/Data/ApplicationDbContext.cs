using Microsoft.EntityFrameworkCore;
using NoCodePlatform.Web.Domain.Entities;

namespace NoCodePlatform.Web.Infrastructure.Data
{
    /// <summary>
    /// Ana veritabanı context sınıfı
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSets
        public DbSet<Project> Projects { get; set; }
        public DbSet<Diagram> Diagrams { get; set; }
        public DbSet<DatabaseSchema> DatabaseSchemas { get; set; }
        public DbSet<DatabaseTable> DatabaseTables { get; set; }
        public DbSet<ApiEndpoint> ApiEndpoints { get; set; }
        public DbSet<EndpointParameter> EndpointParameters { get; set; }
        public DbSet<EndpointResponse> EndpointResponses { get; set; }
        public DbSet<ValidationRule> ValidationRules { get; set; }
        public DbSet<View> Views { get; set; }
        public DbSet<BusinessFlow> BusinessFlows { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Project yapılandırması
            modelBuilder.Entity<Project>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Description).HasMaxLength(1000);
                entity.Property(e => e.UserId).IsRequired().HasMaxLength(450);
                entity.Property(e => e.Status).HasConversion<int>();

                // İlişkiler
                entity.HasMany(e => e.Diagrams)
                    .WithOne(d => d.Project)
                    .HasForeignKey(d => d.ProjectId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(e => e.DatabaseSchemas)
                    .WithOne(d => d.Project)
                    .HasForeignKey(d => d.ProjectId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(e => e.ApiEndpoints)
                    .WithOne(a => a.Project)
                    .HasForeignKey(a => a.ProjectId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(e => e.Views)
                    .WithOne(v => v.Project)
                    .HasForeignKey(v => v.ProjectId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(e => e.BusinessFlows)
                    .WithOne(b => b.Project)
                    .HasForeignKey(b => b.ProjectId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Diagram yapılandırması
            modelBuilder.Entity<Diagram>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Type).HasConversion<int>();
                entity.Property(e => e.Data).HasColumnType("nvarchar(max)");
            });

            // DatabaseSchema yapılandırması
            modelBuilder.Entity<DatabaseSchema>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.Property(e => e.TablesJson).HasColumnType("nvarchar(max)");
                entity.Property(e => e.ConnectionsJson).HasColumnType("nvarchar(max)");

                entity.HasMany(e => e.DatabaseTables)
                    .WithOne(t => t.DatabaseSchema)
                    .HasForeignKey(t => t.DatabaseSchemaId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // DatabaseTable yapılandırması
            modelBuilder.Entity<DatabaseTable>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.TableName).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Columns).HasColumnType("nvarchar(max)");
                entity.Property(e => e.PrimaryKey).HasMaxLength(200);
                entity.Property(e => e.ForeignKeys).HasColumnType("nvarchar(max)");
            });

            // ApiEndpoint yapılandırması
            modelBuilder.Entity<ApiEndpoint>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Method).HasConversion<int>();
                entity.Property(e => e.Route).IsRequired().HasMaxLength(500);
                entity.Property(e => e.RequestModel).HasColumnType("nvarchar(max)");
                entity.Property(e => e.ResponseModel).HasColumnType("nvarchar(max)");
                entity.Property(e => e.AuthenticationType).HasConversion<int>();
                entity.Property(e => e.ApiKey).HasMaxLength(500);
                entity.Property(e => e.Version).HasMaxLength(10);

                entity.HasMany(e => e.Parameters)
                    .WithOne(p => p.ApiEndpoint)
                    .HasForeignKey(p => p.ApiEndpointId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(e => e.Responses)
                    .WithOne(r => r.ApiEndpoint)
                    .HasForeignKey(r => r.ApiEndpointId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // EndpointParameter yapılandırması
            modelBuilder.Entity<EndpointParameter>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.Property(e => e.DataType).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Description).HasMaxLength(500);
            });

            // EndpointResponse yapılandırması
            modelBuilder.Entity<EndpointResponse>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.DataType).HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.Schema).HasColumnType("nvarchar(max)");
            });

            // ValidationRule yapılandırması
            modelBuilder.Entity<ValidationRule>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.Property(e => e.DataType).HasConversion<int>();
                entity.Property(e => e.Pattern).HasMaxLength(500);
                entity.Property(e => e.ErrorMessage).HasMaxLength(500);
            });

            // View yapılandırması
            modelBuilder.Entity<View>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Components).HasColumnType("nvarchar(max)");
                entity.Property(e => e.Layout).HasColumnType("nvarchar(max)");
                entity.Property(e => e.Template).HasMaxLength(100);
            });

            // BusinessFlow yapılandırması
            modelBuilder.Entity<BusinessFlow>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.Property(e => e.FlowData).HasColumnType("nvarchar(max)");
                entity.Property(e => e.Triggers).HasColumnType("nvarchar(max)");
                entity.Property(e => e.Actions).HasColumnType("nvarchar(max)");
            });
        }
    }
}

