using Microsoft.EntityFrameworkCore;
using OfimaiaAPI.Models;

namespace OfimaiaAPI.Data
{
    public class OfimaiaDbContext : DbContext
    {
        public OfimaiaDbContext(DbContextOptions<OfimaiaDbContext> options) : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<ConfiguracionSistema> ConfiguracionSistema { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de Employee
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.ToTable("Employee");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FirstName).IsRequired().HasMaxLength(80);
                entity.Property(e => e.LastName).IsRequired().HasMaxLength(80);
                entity.Property(e => e.DocumentNumber).HasMaxLength(30);
                entity.Property(e => e.Email).HasMaxLength(150);
                entity.Property(e => e.Phone).HasMaxLength(30);
                entity.Property(e => e.Salary).HasColumnType("decimal(18,2)");
                entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)");
                
                // Relación con Department
                entity.HasOne(e => e.Department)
                      .WithMany(d => d.Employees)
                      .HasForeignKey(e => e.DepartmentId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // Configuración de User
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("User");
                entity.HasKey(u => u.Id);
                entity.Property(u => u.Email).IsRequired().HasMaxLength(150);
                entity.Property(u => u.PasswordHash).IsRequired().HasMaxLength(255);
                entity.Property(u => u.Role).HasMaxLength(20);
                entity.Property(u => u.CreatedAt).HasColumnType("datetime2(7)");
                
                // Índice único para email
                entity.HasIndex(u => u.Email).IsUnique();
            });

            // Configuración de Department
            modelBuilder.Entity<Department>(entity =>
            {
                entity.ToTable("Department");
                entity.HasKey(d => d.Id);
                entity.Property(d => d.Id).HasColumnName("Id");
                entity.Property(d => d.Name).IsRequired().HasMaxLength(100).HasColumnName("Name");
                entity.Property(d => d.IsActive).HasColumnName("IsActive");
                entity.Property(d => d.CreatedAt).HasColumnType("datetime2(7)").HasColumnName("CreatedAt");
                
                // Índice único para el nombre del departamento
                entity.HasIndex(d => d.Name).IsUnique();
            });

            // Configuración de ConfiguracionSistema
            modelBuilder.Entity<ConfiguracionSistema>(entity =>
            {
                entity.ToTable("ConfiguracionSistema");
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Parametro).IsRequired().HasMaxLength(100);
                entity.Property(c => c.Valor).HasMaxLength(500);
                entity.Property(c => c.Descripcion).HasMaxLength(1000);
                entity.Property(c => c.FechaCreacion).HasColumnType("datetime2(7)");
                entity.Property(c => c.FechaModificacion).HasColumnType("datetime2(7)");
            });
        }
    }
}
