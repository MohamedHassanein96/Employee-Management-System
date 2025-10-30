using Employee_Management_System.Abstractions.Consts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Employee_Management_System.Persistence.EntitiesConfigurations
{
    public class UserRoleConfiguration : IEntityTypeConfiguration<IdentityUserRole<string>>
    {
        public void Configure(EntityTypeBuilder<IdentityUserRole<string>> builder)
        {
            builder.HasData([
                new IdentityUserRole<string>
                    {
                         RoleId = DefaultRoles.HRRoleId,
                         UserId = DefaultUsers.HRId,
                    },
                 new IdentityUserRole<string>
                    {
                         RoleId = DefaultRoles.ManagerRoleId,
                         UserId = DefaultUsers.ManagerId,
                    }, 
                new IdentityUserRole<string>
                    {
                         RoleId = DefaultRoles.MemberRoleId,
                         UserId = DefaultUsers.MemberId,
                    },

            ]);
        }
    }
}
