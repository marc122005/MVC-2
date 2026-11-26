using GymMangement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymMangement.Configurations
{
    public class GymUserConfiguration<TUser> : IEntityTypeConfiguration<TUser> where TUser : GymUser
    {
        public void Configure(EntityTypeBuilder<TUser> builder)
        {
            builder.Property(U => U.Name).HasColumnType("VarChar(100)").IsRequired();
            builder.Property(U => U.Email).HasColumnType("VarChar(100)").IsRequired();
            builder.Property(U => U.Phone).HasColumnType("VarChar(11)").IsRequired();

            //unique constraints
            builder.HasIndex(U => U.Email).IsUnique();
            builder.HasIndex(U => U.Phone).IsUnique();

            // email and phone validation
            builder.ToTable(X =>
            {
                X.HasCheckConstraint("CK_Email_Validation", "Email LIKE '_%@_%.___%'");
                X.HasCheckConstraint("CK_Phone_Validation", "len(Phone) = 11 And (Phone LIKE '012%' or Phone LIKE '015%' or Phone LIKE '010%' or Phone LIKE '011%')");
            });

        }
    }
}
