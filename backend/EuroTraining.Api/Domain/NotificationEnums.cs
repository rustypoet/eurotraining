namespace EuroTraining.Api.Domain;

public enum NotificationType
{
    EnrollmentReceived,
    EnrollmentApproved,
    EnrollmentRejected,
    InstallmentPaid,
    DiplomaIssued
}

public enum NotificationChannel
{
    Email,
    Sms
}

public enum NotificationStatus
{
    Pending,
    Sent,
    Failed
}
