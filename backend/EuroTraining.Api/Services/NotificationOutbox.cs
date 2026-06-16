using EuroTraining.Api.Data;
using EuroTraining.Api.Domain;
using EuroTraining.Api.Domain.Entities;

namespace EuroTraining.Api.Services;

/// <summary>
/// Transactional-notification outbox (MIC-03 / MCD-06 / MFN-05). There is no real
/// email/SMS provider — every key event RECORDS a notification row describing what
/// WOULD be sent, viewable by admins. A production worker would later dispatch these
/// rows via SendGrid/SMS; here we mark them Sent immediately to simulate dispatch.
/// </summary>
public static class NotificationOutbox
{
    public static async Task RecordAsync(
        AppDbContext db,
        NotificationType type,
        NotificationChannel channel,
        string recipient,
        string subject,
        string body,
        string? relatedRef = null)
    {
        var now = DateTime.UtcNow;
        var n = new Notification
        {
            Type = type,
            Channel = channel,
            Recipient = recipient,
            Subject = subject,
            Body = body,
            Status = NotificationStatus.Sent,
            RelatedRef = relatedRef,
            CreatedAt = now,
            SentAt = now
        };

        db.Set<Notification>().Add(n);
        await db.SaveChangesAsync();
    }

    public static string ForType(NotificationType type) => type switch
    {
        NotificationType.EnrollmentReceived => "Înscriere primită",
        NotificationType.EnrollmentApproved => "Înscriere aprobată",
        NotificationType.EnrollmentRejected => "Înscriere respinsă",
        NotificationType.InstallmentPaid => "Rată plătită",
        NotificationType.DiplomaIssued => "Diplomă emisă",
        _ => type.ToString()
    };

    public static string ForStatus(NotificationStatus status) => status switch
    {
        NotificationStatus.Pending => "În așteptare",
        NotificationStatus.Sent => "Trimisă",
        NotificationStatus.Failed => "Eșuată",
        _ => status.ToString()
    };
}
