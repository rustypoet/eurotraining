namespace EuroTraining.Api.Domain.Entities;

public class Voucher
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public int DiscountPercent { get; set; }
    public string? Description { get; set; }
    public VoucherStatus Status { get; set; } = VoucherStatus.Active;
    public DateOnly? ExpiresAt { get; set; }
    public int MaxUses { get; set; } = 1;
    public int UsedCount { get; set; }
    public DateTime CreatedAt { get; set; }
}
