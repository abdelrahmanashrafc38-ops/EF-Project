using EmpProjSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace EmpProjSystem.Data
{
    public class AppDbContext : DbContext
    {
        public virtual DbSet<Department> Departments { get; set; }
        public virtual DbSet<Employee> Employees { get; set; }
        public virtual DbSet<Project> Projects { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=EmpProjSystem.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Department>()
                .HasMany(d => d.Employees)
                .WithOne(e => e.Department)
                .HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Employee>()
                .HasMany(e => e.Projects)
                .WithMany(p => p.Employees)
                .UsingEntity(j => j.ToTable("EmployeeProjects"));

            modelBuilder.Entity<Department>().HasData(
                new Department { DepartmentId = 1, DepartmentName = "IT", Location = "Floor 1" },
                new Department { DepartmentId = 2, DepartmentName = "HR", Location = "Floor 2" }
            );

            modelBuilder.Entity<Project>().HasData(
                new Project { ProjectId = 1, ProjectName = "Alpha", Description = "First Project", StartDate = new DateTime(2024, 1, 1) },
                new Project { ProjectId = 2, ProjectName = "Beta", Description = "Second Project", StartDate = new DateTime(2024, 6, 1) }
            );
        }
    }
}
