using System;
using EmpProjSystem.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

#nullable disable

namespace EmpProjSystem.Migrations
{
    [DbContext(typeof(AppDbContext))]
    partial class AppDbContextModelSnapshot : ModelSnapshot
    {
        protected override void BuildModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder.HasAnnotation("ProductVersion", "8.0.0");

            modelBuilder.Entity("EmpProjSystem.Models.Department", b =>
            {
                b.Property<int>("DepartmentId").ValueGeneratedOnAdd().HasColumnType("INTEGER");
                b.Property<string>("DepartmentName").IsRequired().HasMaxLength(100).HasColumnType("TEXT");
                b.Property<string>("Location").HasMaxLength(200).HasColumnType("TEXT");
                b.HasKey("DepartmentId");
                b.ToTable("Departments");
                b.HasData(
                    new { DepartmentId = 1, DepartmentName = "IT", Location = "Floor 1" },
                    new { DepartmentId = 2, DepartmentName = "HR", Location = "Floor 2" });
            });

            modelBuilder.Entity("EmpProjSystem.Models.Employee", b =>
            {
                b.Property<int>("EmployeeId").ValueGeneratedOnAdd().HasColumnType("INTEGER");
                b.Property<int?>("DepartmentId").HasColumnType("INTEGER");
                b.Property<string>("Email").HasMaxLength(100).HasColumnType("TEXT");
                b.Property<string>("EmployeeName").IsRequired().HasMaxLength(100).HasColumnType("TEXT");
                b.Property<decimal>("Salary").HasColumnType("TEXT");
                b.HasKey("EmployeeId");
                b.HasIndex("DepartmentId");
                b.ToTable("Employees");
            });

            modelBuilder.Entity("EmpProjSystem.Models.Project", b =>
            {
                b.Property<int>("ProjectId").ValueGeneratedOnAdd().HasColumnType("INTEGER");
                b.Property<string>("Description").HasMaxLength(300).HasColumnType("TEXT");
                b.Property<string>("ProjectName").IsRequired().HasMaxLength(100).HasColumnType("TEXT");
                b.Property<DateTime>("StartDate").HasColumnType("TEXT");
                b.HasKey("ProjectId");
                b.ToTable("Projects");
                b.HasData(
                    new { ProjectId = 1, ProjectName = "Alpha", Description = "First Project", StartDate = new DateTime(2024, 1, 1) },
                    new { ProjectId = 2, ProjectName = "Beta", Description = "Second Project", StartDate = new DateTime(2024, 6, 1) });
            });

            modelBuilder.Entity("EmployeeProject", b =>
            {
                b.Property<int>("EmployeesEmployeeId").HasColumnType("INTEGER");
                b.Property<int>("ProjectsProjectId").HasColumnType("INTEGER");
                b.HasKey("EmployeesEmployeeId", "ProjectsProjectId");
                b.HasIndex("ProjectsProjectId");
                b.ToTable("EmployeeProjects");
            });

            modelBuilder.Entity("EmpProjSystem.Models.Employee", b =>
            {
                b.HasOne("EmpProjSystem.Models.Department", "Department")
                    .WithMany("Employees")
                    .HasForeignKey("DepartmentId")
                    .OnDelete(DeleteBehavior.SetNull);
                b.Navigation("Department");
            });

            modelBuilder.Entity("EmployeeProject", b =>
            {
                b.HasOne("EmpProjSystem.Models.Employee", null)
                    .WithMany()
                    .HasForeignKey("EmployeesEmployeeId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();
                b.HasOne("EmpProjSystem.Models.Project", null)
                    .WithMany()
                    .HasForeignKey("ProjectsProjectId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();
            });

            modelBuilder.Entity("EmpProjSystem.Models.Department", b =>
            {
                b.Navigation("Employees");
            });

            modelBuilder.Entity("EmpProjSystem.Models.Employee", b =>
            {
                b.Navigation("Projects");
            });

            modelBuilder.Entity("EmpProjSystem.Models.Project", b =>
            {
                b.Navigation("Employees");
            });
#pragma warning restore 612, 618
        }
    }
}
