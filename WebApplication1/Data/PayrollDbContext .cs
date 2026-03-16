using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data
{
    public class PayrollDbContext : DbContext
    {
        public PayrollDbContext(DbContextOptions<PayrollDbContext> options)
            : base(options)
        {
        }

        public DbSet<EmployeePayroll> EmployeePayrolls => Set<EmployeePayroll>();
        public DbSet<PayPayroll> PayPayrolls => Set<PayPayroll>();
        public DbSet<PayComponent> PayComponents => Set<PayComponent>();
        public DbSet<PayPayrollDetail> PayPayrollDetails => Set<PayPayrollDetail>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<EmployeePayroll>(entity =>
            {
                entity.HasNoKey();
                entity.ToView("VW_PAY_EMPLOYEE_PAYROLL_DYNAMIC_LIST");
            });

            modelBuilder.Entity<PayPayroll>(entity =>
            {
                entity.ToTable("PAY_PAYROLL");
            });

            modelBuilder.Entity<PayComponent>(entity =>
            {
                entity.ToTable("PAY_COMPONENT");
            });

            modelBuilder.Entity<PayPayrollDetail>(entity =>
            {
                entity.ToTable("PAY_PAYROLL_DETAILS", tb =>
                {
                    tb.HasTrigger("trg_AfterInsert_ReplaceFormula");
                });
            });
        }
    }
}
