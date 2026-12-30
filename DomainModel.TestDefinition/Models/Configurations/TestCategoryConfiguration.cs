using DomainModel.TestDefinition.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DomainModel.TestDefinition.Models.Configurations
{
    public class TestCategoryConfiguration : IEntityTypeConfiguration<TestCategory>
    {
        public void Configure(EntityTypeBuilder<TestCategory> builder)
        {
            builder.Property(x => x.TestCategoryName).IsRequired().HasMaxLength(200);
        }
    }
}
