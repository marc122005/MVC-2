using GymMangement.Models;
using Microsoft.EntityFrameworkCore;

namespace GymMangement.Configurations
{
    public class PlansConfiguration : IEntityTypeConfiguration<Plans>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Plans> builder)
        {
            builder.Property(p => p.StartDate).HasDefaultValueSql("GETDATE()");

            // add constraints
            builder.ToTable(x =>
            {
                x.HasCheckConstraint("CK_Plans_DurationDays", "DurationDays between 1 and 365");

            });
        }
    }
}
