using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC_Session_02.Entities;

namespace MVC_Session_02.Context.Confugration
{
    public class TrainerConfugration : IEntityTypeConfiguration<Trainer>
    {
        public void Configure(EntityTypeBuilder<Trainer> builder)
        {
            builder.Property(P => P.Name).HasMaxLength(50);
            builder.Property(P => P.Email).HasMaxLength(100);
            builder.Property(P => P.Phone).HasMaxLength(11);
            builder.Property(P => P.HireDate).HasDefaultValueSql("GetDate()");

            builder.ToTable(X =>
            {

                X.HasCheckConstraint("CK_EmailConstraint","Email Like '_%@_%._%' ");
                X.HasCheckConstraint("CK_PhoneConstraint", "Len(Phone)=11 and (Phone like  '010%' or Phone like '011%' Or Phone like '012%' Or Phone like '015%' )");


            });

            builder.ComplexProperty(P => P.Address);

            builder.HasIndex(P => P.Email).IsUnique();
        }

    }
}
