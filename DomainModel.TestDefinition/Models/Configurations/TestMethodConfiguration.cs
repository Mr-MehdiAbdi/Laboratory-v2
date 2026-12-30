using DomainModel.TestDefinition.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DomainModel.TestDefinition.Models.Configurations
{
    public class TestMethodConfiguration : IEntityTypeConfiguration<TestMethod>
    {
        public void Configure(EntityTypeBuilder<TestMethod> builder)
        {
            builder.HasKey(x => x.TestMothodId);
            builder.Property(x => x.TestMothodId).ValueGeneratedNever();
            builder.Property(x => x.Description).HasMaxLength(1000);
            builder.Property(x => x.TestMethodName).IsRequired().HasMaxLength(200);
        }
    }
}
