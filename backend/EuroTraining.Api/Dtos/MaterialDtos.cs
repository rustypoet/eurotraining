namespace EuroTraining.Api.Dtos;

public record MaterialDto(
    int Id,
    int CourseId,
    string Title,
    string? Description,
    string FileName,
    string ContentType,
    long SizeBytes,
    string DownloadUrl,
    DateTime UploadedAt
);
