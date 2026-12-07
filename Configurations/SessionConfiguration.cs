using G_ASP_NET_80_MVC.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace G_ASP_NET_80_MVC.Configurations
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(x => x.CreatedAt)
                .HasDefaultValueSql("GETDATE()");

            builder.ToTable(x =>
            {
                x.HasCheckConstraint("Ck_SessionCapacity", "[Capacity] >= 1 AND [Capacity] <= 25");
                x.HasCheckConstraint("Ck_SessionEndDate", "[EndTime] > [StartTime]");
            });

            builder.HasOne(x => x.Trainer)
                .WithMany(x=>x.TrainerSessions)
                .HasForeignKey(x => x.trainerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
