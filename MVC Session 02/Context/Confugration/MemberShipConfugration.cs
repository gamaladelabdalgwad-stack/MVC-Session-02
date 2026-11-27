using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC_Session_02.Entities;

namespace MVC_Session_02.Context.Confugration
{
    public class MemberShipConfugration : IEntityTypeConfiguration<MemberShip>
    {
        public void Configure(EntityTypeBuilder<MemberShip> builder)
        {
            builder.Property(P => P.StartDate).HasDefaultValueSql("GetDate()");

            builder.HasOne(P => P.Member).WithMany(M => M.MemberShips).HasForeignKey(P => P.MemberId);

            builder.HasOne(P => P.Plan).WithMany(P => P.MemberShips).HasForeignKey(P=>P.PlanId);
        }
    }
}
