using EuroTraining.Api.Domain;
using EuroTraining.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace EuroTraining.Api.Data.Configurations;

public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> e)
    {
        e.ToTable("notifications");
        e.Property(n => n.Type)
            .HasConversion(new EnumToStringConverter<NotificationType>())
            .HasColumnType("text");
        e.Property(n => n.Channel)
            .HasConversion(new EnumToStringConverter<NotificationChannel>())
            .HasColumnType("text");
        e.Property(n => n.Status)
            .HasConversion(new EnumToStringConverter<NotificationStatus>())
            .HasColumnType("text");
    }
}
