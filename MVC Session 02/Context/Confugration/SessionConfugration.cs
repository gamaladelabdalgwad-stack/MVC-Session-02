using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC_Session_02.Entities;

namespace MVC_Session_02.Context.Confugration
{
    public class SessionConfugration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(P => P.StartDate).HasDefaultValueSql("GetDate()");

            builder.ToTable(X =>
            {
                X.HasCheckConstraint("CK_CapacityConistran", "Capacity Between 1 and 25");
                X.HasCheckConstraint("CK_EndDateConistran", "EndDate > StartDate");

            });


            builder.HasOne(S => S.Trainer).WithMany(T=>T.Sessions)
                .HasForeignKey(S=>S.TrainerId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
