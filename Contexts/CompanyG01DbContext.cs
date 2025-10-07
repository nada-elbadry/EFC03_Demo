
using Demo.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;

namespace EF01.Contexts
{
    internal class CompanyG01DbContext : DbContext
    {
        public CompanyG01DbContext() : base() { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=CompanyG01Db;Trusted_Connection=True;TrustServerCertificate=True");
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<EmployeeProject> EmployeeProjects { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // ✅ Configure One-to-One Relationship
            modelBuilder.Entity<Department>()
                .HasOne(d => d.Manager)
                .WithOne(e => e.ManagedDepartment)
                .HasForeignKey<Department>(d => d.DeptManagerId)
                .OnDelete(DeleteBehavior.Restrict); // علشان مايحذفش الموظف لو حذف القسم
            //cascade => يحذف الموظف لو حذف القسم
            //set null => يحط null في ال FK لو حذف القسم
            //restrict => يمنع حذف الموظف لو كان مدير لقسم,efc check if employee is manager for any department before delete 
            //no action => نفس ال restrict,efc will not check if employee is manager for any department before delete 
            //client set null => يحط null في ال FK لو حذف القسم 
            //client cascade => يحذف الموظف لو حذف القسم efc يحذف من ال db

            //modelBuilder.Entity<Employee>()
            //    .HasOne(E => E.MangedDepartment)
            //    .WithOne(D => D.Manger)
            //    .HasForeignKey<Department>(D => D.ManagerId);

            //modelBuilder.Entity<Employee>()
            //    .HasOne<Department>()
            //    .WithOne()
            //    .HasForeignKey<Department>(d => d.ManagerId);

            //modelBuilder.Entity<Address>().ToTable("EmployeesTable").HasKey(A=>A.EmpId);
            //modelBuilder.Entity<Employee>()
            //    .HasOne(E => E.EmpAddress)
            //    .WithOne(A => A.Employee)
            //    .HasForeignKey<Address>(A => A.EmpId);
            //base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            modelBuilder.Entity<Employee>()
                        .HasOne(E => E.ManagedDepartment)
                        .WithOne(D => D.Manager)
                        .HasForeignKey<Department>(D => D.DeptManagerId)
                        .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Employee>()
                        .OwnsOne(E => E.Address, OE =>
                        {
                            OE.Property(A => A.City).HasColumnName("EmployeeCity");
                            OE.Property(A => A.Country).HasColumnName("EmployeeCountry");
                            OE.Property(A => A.Street).HasColumnName("EmployeeStreet");
                        });

            modelBuilder.Entity<Employee>()
                        .HasOne<EmployeeCar>()
                        .WithOne(E => E.Employee)
                        .HasForeignKey<EmployeeCar>(EC => EC.EmployeeId);

            modelBuilder.Entity<Car>()
                        .HasOne<EmployeeCar>()
                        .WithOne(E => E.Car)
                        .HasForeignKey<EmployeeCar>(EC => EC.CarId);

            modelBuilder.Entity<EmployeeCar>().HasKey(EC => EC.EmployeeId);


            modelBuilder.Entity<Employee>()
                        .HasOne(E => E.EmployeeDepartment)
                        .WithMany(D => D.Employees)
                        .HasForeignKey(E => E.DepartmentId)
                        .IsRequired(false)// Make Relationship Required [FK Not Allow Null]	
                        .OnDelete(DeleteBehavior.Restrict);


            //modelBuilder.Entity<Department>()
            //			.HasMany(D => D.Employees)
            //			.WithOne(E => E.EmployeeDepartment)
            //			.HasForeignKey(E => E.DepartmentId)
            //			.IsRequired()// Make Relationship Required [FK Not Allow Null]	
            //			.OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<EmployeeProject>()
                .HasKey(ep => new { ep.EmployeeId, ep.ProjectId });

            modelBuilder.Entity<EmployeeProject>()
                .HasOne(ep => ep.Employee)
                .WithMany(e => e.EmployeeProjects)
                .HasForeignKey(ep => ep.EmployeeId);

            modelBuilder.Entity<EmployeeProject>()
                .HasOne(ep => ep.Project)
                .WithMany(p => p.ProjectEmployees)
                .HasForeignKey(ep => ep.ProjectId);


            //modelBuilder.Entity<Student>()
            //			.HasMany(S => S.Courses)
            //			.WithMany(C => C.Students)
            //			.UsingEntity(RT => 
            //			{
            //				RT.ToTable("Hamda");
            //		    });

            modelBuilder.Entity<StudentCourse>().HasKey(SC => new { SC.StudentId, SC.CourseId });

        }
    }
}
