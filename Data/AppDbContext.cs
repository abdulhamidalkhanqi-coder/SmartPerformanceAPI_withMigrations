using Microsoft.EntityFrameworkCore;
using SmartPerformanceAPI.Models;

namespace SmartPerformanceAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<PerformanceMetric> PerformanceMetrics => Set<PerformanceMetric>();
        public DbSet<EmployeePerformance> EmployeePerformances => Set<EmployeePerformance>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Employee>(eb =>
            {
                eb.HasKey(e => e.Id);
                eb.Property(e => e.FullName).IsRequired().HasMaxLength(200);
            });

            modelBuilder.Entity<PerformanceMetric>(mb =>
            {
                mb.HasKey(m => m.Id);
                mb.Property(m => m.MetricName).IsRequired().HasMaxLength(150);
            });

            modelBuilder.Entity<EmployeePerformance>(pb =>
            {
                pb.HasKey(p => p.Id);
                pb.HasOne(p => p.Employee).WithMany().HasForeignKey(p => p.EmployeeId).OnDelete(DeleteBehavior.Cascade);
                pb.HasOne(p => p.Metric).WithMany().HasForeignKey(p => p.MetricId).OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
