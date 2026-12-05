using HealthNexus.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HealthNexus.Infrastructure.Persistence.Configurations;

public class PersonalApoyoConfiguration : IEntityTypeConfiguration<PersonalApoyo>
{
    public void Configure(EntityTypeBuilder<PersonalApoyo> builder)
    {
        builder.ToTable("PersonalApoyo");
    }
}
