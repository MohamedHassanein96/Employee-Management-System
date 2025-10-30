using Employee_Management_System.Abstractions.Consts;
using Employee_Management_System.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Employee_Management_System.Persistence.EntitiesConfigurations
{
    public class ApplicationUserConfigurations : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.Property(x => x.FirstName).HasMaxLength(100);
            builder.Property(x => x.LastName).HasMaxLength(100);


            builder.HasData( [
                new ApplicationUser
                {
                Id = DefaultUsers.HRId,
                FirstName = "Kareem",
                LastName = "Taha",
                UserName = DefaultUsers.HREmail,
                NormalizedUserName = DefaultUsers.HREmail.ToUpper(),
                Email = DefaultUsers.HREmail,
                NormalizedEmail = DefaultUsers.HREmail.ToUpper(),
                EmailConfirmed = true,
                ConcurrencyStamp = DefaultUsers.HRConcurrencyStamp,
                SecurityStamp = DefaultUsers.HRSecurityStamp,
                PasswordHash = DefaultUsers.HRPassword
            },

                new ApplicationUser
                {
                Id = DefaultUsers.ManagerId,
                FirstName = "Mohamed",
                LastName = "Hassanein",
                UserName = DefaultUsers.ManagerEmail,
                NormalizedUserName = DefaultUsers.ManagerEmail.ToUpper(),
                Email = DefaultUsers.ManagerEmail,
                NormalizedEmail = DefaultUsers.ManagerEmail.ToUpper(),
                EmailConfirmed = true,
                ConcurrencyStamp = DefaultUsers.ManagerConcurrencyStamp,
                SecurityStamp = DefaultUsers.ManagerSecurityStamp,
                PasswordHash = DefaultUsers.ManagerPassword 
            },
            new ApplicationUser
                {
                Id = DefaultUsers.MemberId,
                FirstName = "Adel",
                LastName = "Ahmed",
                UserName = DefaultUsers.MemberEmail,
                NormalizedUserName = DefaultUsers.MemberEmail.ToUpper(),
                Email = DefaultUsers.MemberEmail,
                NormalizedEmail = DefaultUsers.MemberEmail.ToUpper(),
                EmailConfirmed = true,
                ConcurrencyStamp = DefaultUsers.MemberConcurrencyStamp,
                SecurityStamp = DefaultUsers.MemberSecurityStamp,
                PasswordHash = DefaultUsers.MemberPassword
            }]

           );
        }
    }
}
