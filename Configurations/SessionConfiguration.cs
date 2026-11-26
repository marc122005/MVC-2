using GymMangement.Models;
using Microsoft.EntityFrameworkCore;

namespace GymMangement.Configurations
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Session> builder)
        {
            builder.Property( s => s.StartDate).HasDefaultValueSql("GETDATE()");

            // add constraints
            builder.ToTable(x =>
            {
                x.HasCheckConstraint("CK_Session_Capacity", "Capacity between 1 and 25");
                x.HasCheckConstraint("CK_Session_EndDate", "EndDate > StartDate");
            });

            builder.HasOne(s => s.Trainer)
                .WithMany(t => t.Sessions)
                .HasForeignKey(s => s.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
