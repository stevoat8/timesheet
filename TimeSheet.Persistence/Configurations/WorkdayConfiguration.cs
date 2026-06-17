using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TimeSheet.Domain.Models;

namespace TimeSheet.Persistence.Configurations;

public class WorkdayConfiguration : IEntityTypeConfiguration<Workday>
{
    public void Configure(EntityTypeBuilder<Workday> builder)
    {
        builder.ToTable("Workdays");

        builder.HasKey(x => x.Date);

        builder.Property(x => x.Date)
            .HasColumnName("Date");

        builder.Property(x => x.Status)
            .HasColumnName("Status")
            .HasConversion<string>()
            .IsRequired();

        builder.Property(x => x.BillableHours)
            .HasColumnName("BillableHours")
            .IsRequired();

        builder.Property(x => x.NonBillableHours)
            .HasColumnName("NonBillableHours")
            .IsRequired();
    }
}
