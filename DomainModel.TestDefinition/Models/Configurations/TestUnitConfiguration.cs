using DomainModel.TestDefinition.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DomainModel.TestDefinition.Models.Configurations
{
    public class TestUnitConfiguration : IEntityTypeConfiguration<TestUnit>
    {
        public void Configure(EntityTypeBuilder<TestUnit> builder)
        {
            builder.Property(x => x.TestUnitName).HasMaxLength(50);
        }
    }
}
