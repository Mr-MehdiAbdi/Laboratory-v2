using DomainModel.TestDefinition.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DomainModel.TestDefinition.Models.Configurations
{
    public class TestConfiguration : IEntityTypeConfiguration<Test>
    {
        public void Configure(EntityTypeBuilder<Test> builder)
        {
            builder.Property(x => x.TestId).ValueGeneratedNever();
            builder.Property(x => x.TestDescription).HasMaxLength(1000);
            builder.Property(x => x.TestName).IsRequired().HasMaxLength(50);
        }
    }
}
