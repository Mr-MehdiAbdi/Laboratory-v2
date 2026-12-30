using DomainModel.Reception.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DomainModel.Reception.Models.Configurations
{
    public class ReceptionItemConfiguration : IEntityTypeConfiguration<ReceptionItem>
    {
        public void Configure(EntityTypeBuilder<ReceptionItem> builder)
        {
            builder.Property(x => x.TestAnswerDescription).HasMaxLength(400);
            builder.Property(x => x.TestName).IsRequired().HasMaxLength(50);
        }
    }
}
