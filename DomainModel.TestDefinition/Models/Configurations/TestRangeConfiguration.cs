using DomainModel.TestDefinition.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DomainModel.TestDefinition.Models.Configurations
{
    public class TestRangeConfiguration : IEntityTypeConfiguration<TestRange>
    {
        public void Configure(EntityTypeBuilder<TestRange> builder)
        {
            builder.Property(x => x.IsEmergency).HasDefaultValue(false);
            builder.Property(x => x.TestRangeName).IsRequired().HasMaxLength(200);
        }
    }
}
