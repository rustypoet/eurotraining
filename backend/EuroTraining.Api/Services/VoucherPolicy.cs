using EuroTraining.Api.Domain;
using EuroTraining.Api.Domain.Entities;

namespace EuroTraining.Api.Services;

/// <summary>
/// Single source of truth for whether a voucher can currently be applied (MFN-06).
/// Shared by the public validation endpoint and the enrollment flow.
/// </summary>
public static class VoucherPolicy
{
    public static (bool usable, string message) Evaluate(Voucher? voucher, DateOnly today)
    {
        if (voucher == null)
            return (false, "Codul introdus nu este valid.");

        if (voucher.Status == VoucherStatus.Disabled)
            return (false, "Acest voucher a fost dezactivat.");

        if (voucher.ExpiresAt.HasValue && voucher.ExpiresAt.Value < today)
            return (false, "Acest voucher a expirat.");

        if (voucher.UsedCount >= voucher.MaxUses)
            return (false, "Acest voucher a fost deja folosit.");

        return (true, $"Voucher valid — reducere {voucher.DiscountPercent}%.");
    }

    public static string ForStatus(VoucherStatus status) => status switch
    {
        VoucherStatus.Active => "Activ",
        VoucherStatus.Disabled => "Dezactivat",
        VoucherStatus.Expired => "Expirat",
        VoucherStatus.Used => "Folosit",
        _ => status.ToString()
    };
}
