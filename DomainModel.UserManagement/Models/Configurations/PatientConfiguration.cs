using DomainModel.UserManagement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DomainModel.UserManagement.Models.Configurations
{
    public class PatientConfiguration : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> builder)
        {
            builder.Property(x => x.PatientId).ValueGeneratedNever();
            builder.Property(x => x.Address).HasMaxLength(600);
            builder.Property(x => x.BirthDate).HasColumnType("datetime");
            builder.Property(x => x.NationalCode).IsRequired().HasMaxLength(11);
        }
    }
}
