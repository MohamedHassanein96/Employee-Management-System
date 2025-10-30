using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Employee_Management_System.Persistence.EntitiesConfigurations
{
    public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.HasKey(d => d.Id);
            builder.HasQueryFilter(d => !d.IsDeleted);

            builder.HasIndex(d => d.Name).IsUnique();

            builder.Property(d => d.Name).HasMaxLength(50).IsRequired();

            builder.HasMany(d => d.Employees)
                   .WithOne(e => e.Department)
                   .HasForeignKey(e => e.DepartmentId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
