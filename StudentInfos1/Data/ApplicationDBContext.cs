using Microsoft.EntityFrameworkCore;
using StudentInfos1.Model;

namespace StudentInfos1.Data
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : base(options)
        {
        }
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Section> Sections { get; set; }    
        public DbSet<Enrollment> Enrollments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Student>(entity =>
            {
                entity.Property(s => s.StudentNo).IsRequired().HasMaxLength(20);
                entity.Property(s => s.FirstName).IsRequired();
                entity.Property(s => s.LastName).IsRequired();
                entity.Property(s => s.Email).IsRequired();
            });

            modelBuilder.Entity<Course>(entity =>
            {
                entity.Property(c => c.Code).IsRequired();
                entity.Property(c => c.Title).IsRequired();
                entity.Property(c => c.Units).IsRequired();
            });

            modelBuilder.Entity<Department>(entity =>
            {
                entity.Property(d => d.Code).IsRequired();
                entity.Property(d => d.Name).IsRequired();
            });

            modelBuilder.Entity<Instructor>(entity => {
                entity.Property(i => i.EmployeeNo).IsRequired();
                entity.Property(i => i.FirstName).IsRequired();
                entity.Property(i => i.LastName).IsRequired();
                entity.Property(i => i.Email).IsRequired();
                entity.HasOne<Department>().WithMany().HasForeignKey(i => i.DepartmentId).IsRequired();
            });

            modelBuilder.Entity<Section>(entity => {
                entity.Property(s => s.SectionCode).IsRequired();
                entity.Property(s => s.Room).IsRequired();
                entity.Property(s => s.Schedule).IsRequired();
                entity.HasOne<Course>().WithMany().HasForeignKey(s => s.CourseId).IsRequired();
                entity.HasOne<Instructor>().WithMany().HasForeignKey(s => s.InstructorId).IsRequired();
            });

            modelBuilder.Entity<Enrollment>(entity => {
                entity.Property(e => e.Semester).IsRequired();
                entity.Property(e => e.Grade).HasPrecision(3, 2).IsRequired();
                entity.HasOne<Student>().WithMany().HasForeignKey(e => e.StudentId).IsRequired();
                entity.HasOne<Course>().WithMany().HasForeignKey(e => e.CourseId).IsRequired();
            });
        }
    }
}
