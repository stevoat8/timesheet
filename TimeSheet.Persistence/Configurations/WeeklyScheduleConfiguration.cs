using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TimeSheet.Domain.Models;

namespace TimeSheet.Persistence.Configurations;

public class WeeklyScheduleConfiguration : IEntityTypeConfiguration<WeeklySchedule>
{
    public void Configure(EntityTypeBuilder<WeeklySchedule> builder)
    {
        builder.ToTable("WeeklySchedules");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("Id");

        builder.Property(x => x.ValidFrom)
            .HasColumnName("ValidFrom")
            .IsRequired();

        builder.Property(x => x.ValidTo)
            .HasColumnName("ValidTo");

        builder.Property(x => x.MondayHours)
            .HasColumnName("MondayHours")
            .IsRequired();

        builder.Property(x => x.TuesdayHours)
            .HasColumnName("TuesdayHours")
            .IsRequired();

        builder.Property(x => x.WednesdayHours)
            .HasColumnName("WednesdayHours")
            .IsRequired();

        builder.Property(x => x.ThursdayHours)
            .HasColumnName("ThursdayHours")
            .IsRequired();

        builder.Property(x => x.FridayHours)
            .HasColumnName("FridayHours")
            .IsRequired();
    }
}
