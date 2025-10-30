using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Employee_Management_System.Persistence.EntitiesConfigurations
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.HasKey(x => x.Id);
            builder.HasQueryFilter(x => !x.IsDeleted);
            builder.Property(x => x.JoiningDate).HasDefaultValueSql("GETUTCDATE()");
  

            builder.HasOne(e=>e.Department)
                .WithMany(d=>d.Employees)
                .HasForeignKey(e=>e.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.HasOne(e => e.User)
               .WithOne()
               .HasForeignKey<Employee>(e=>e.UserId)
               .OnDelete(DeleteBehavior.Restrict);




        }
    }
}
