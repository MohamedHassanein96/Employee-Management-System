using Employee_Management_System.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Employee_Management_System.Persistence.EntitiesConfigurations
{
    public class SalaryConfiguration : IEntityTypeConfiguration<Salary>
    {
        public void Configure(EntityTypeBuilder<Salary> builder)
        {
            builder.HasKey(s => s.Id); 

            builder.HasOne(s => s.Employee)
                   .WithMany(e => e.Salaries)
                   .HasForeignKey(s => s.EmployeeId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.Property(s => s.Amount)
                   .HasColumnType("decimal(18,2)") 
                   .IsRequired();


            builder.Property(s => s.EffectiveFrom)
                   .HasDefaultValueSql("GETUTCDATE()");

            builder.Property(s => s.EffectiveTo)
                  .IsRequired(false);
        }
    }
}
