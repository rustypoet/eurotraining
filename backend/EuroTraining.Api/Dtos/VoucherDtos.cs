using System.ComponentModel.DataAnnotations;

namespace EuroTraining.Api.Dtos;

public record VoucherValidationDto(
    bool Valid,
    string Code,
    int DiscountPercent,
    string Message
);

public record VoucherDto(
    int Id,
    string Code,
    int DiscountPercent,
    string? Description,
    string Status,
    string StatusLabel,
    DateOnly? ExpiresAt,
    int MaxUses,
    int UsedCount,
    DateTime CreatedAt
);

public record VoucherCreateDto(
    [Required, Range(1, 100)] int DiscountPercent,
    [Range(1, 500)] int Count = 1,
    string? Prefix = null,
    string? Description = null,
    DateOnly? ExpiresAt = null,
    [Range(1, 100000)] int MaxUses = 1
);
