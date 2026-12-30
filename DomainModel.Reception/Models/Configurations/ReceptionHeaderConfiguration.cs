using DomainModel.Reception.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DomainModel.Reception.Models.Configurations
{
    public class ReceptionHeaderConfiguration : IEntityTypeConfiguration<ReceptionHeader>
    {
        public void Configure(EntityTypeBuilder<ReceptionHeader> builder)
        {
            builder.Property(x => x.DoctorName).IsRequired().HasMaxLength(200);
            builder.Property(x => x.ReceptionDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        }
    }
}
