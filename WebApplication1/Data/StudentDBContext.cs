using Microsoft.EntityFrameworkCore;
using WebApplication1.Entities;
namespace WebApplication1.Data
{
    public class StudentDBContext:DbContext
    {
        public StudentDBContext(DbContextOptions<StudentDBContext> options) : base(options) { }

        public DbSet<Student> students { get; set; }
        public DbSet<Department> departments { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>(e =>
            {

                e.HasOne(s => s.Department)
                .WithMany(d => d.Students)
                .HasForeignKey(s => s.DeptId)
                .OnDelete(DeleteBehavior.Restrict);

                e.Property(s => s.Gender)
                .HasConversion<string>();

                e.ToTable(t => {
                    t.HasCheckConstraint("c1", "[Gender] in ('M', 'F')");
                });

            });




        }
    }
}
