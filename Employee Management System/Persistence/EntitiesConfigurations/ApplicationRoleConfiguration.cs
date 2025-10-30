using Employee_Management_System.Abstractions.Consts;
using Employee_Management_System.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Employee_Management_System.Persistence.EntitiesConfigurations
{
    public class ApplicationRoleConfiguration : IEntityTypeConfiguration<ApplicationRole>
    {
        public void Configure(EntityTypeBuilder<ApplicationRole> builder)
        {
            builder.HasData([
                new ApplicationRole{
                     Id =DefaultRoles.HRRoleId,
                     Name=DefaultRoles.HR,
                     NormalizedName=DefaultRoles.HR.ToUpper(),
                     ConcurrencyStamp=DefaultRoles.HRRoleConcurrencyStamp,
                },
                new ApplicationRole{
                     Id =DefaultRoles.ManagerRoleId,
                     Name=DefaultRoles.Manager,
                     NormalizedName=DefaultRoles.Manager.ToUpper(),
                     ConcurrencyStamp=DefaultRoles.ManagerRoleConcurrencyStamp,
                },
                new ApplicationRole{
                     Id =DefaultRoles.MemberRoleId,
                     Name=DefaultRoles.Member,
                     NormalizedName=DefaultRoles.Member.ToUpper(),
                     ConcurrencyStamp=DefaultRoles.MemberRoleConcurrencyStamp,
                     IsDefault = true

                }
            ]);
        }
    }
}
