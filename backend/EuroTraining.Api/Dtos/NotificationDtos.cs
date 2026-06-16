namespace EuroTraining.Api.Dtos;

public record NotificationDto(
    int Id,
    string Type,
    string TypeLabel,
    string Channel,
    string Recipient,
    string Subject,
    string Body,
    string Status,
    string StatusLabel,
    string? RelatedRef,
    DateTime CreatedAt
);
