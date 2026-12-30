using DomainModel.TestDefinition.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DomainModel.TestDefinition.Models.Configurations
{
    public class TestPriceConfiguration : IEntityTypeConfiguration<TestPrice>
    {
        public void Configure(EntityTypeBuilder<TestPrice> builder)
        {
            builder.Property(x => x.FromDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            builder.Property(x => x.ToDate).HasColumnType("datetime");
        }
    }
}
