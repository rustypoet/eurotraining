using EuroTraining.Api.Data;
using EuroTraining.Api.Domain;
using EuroTraining.Api.Domain.Entities;
using EuroTraining.Api.Dtos;
using EuroTraining.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EuroTraining.Api.Controllers;

[ApiController]
[Route("api/admin/notifications")]
[Authorize(Policy = "AdminOrOperator")]
public class AdminNotificationsController : ControllerBase
{
    private readonly AppDbContext _db;

    public AdminNotificationsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<NotificationDto>>> GetNotifications(
        [FromQuery] string? type,
        [FromQuery] string? status)
    {
        var query = _db.Set<Notification>().AsQueryable();

        if (!string.IsNullOrWhiteSpace(type) && Enum.TryParse<NotificationType>(type, out var typeEnum))
            query = query.Where(n => n.Type == typeEnum);

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<NotificationStatus>(status, out var statusEnum))
            query = query.Where(n => n.Status == statusEnum);

        var notifications = await query.OrderByDescending(n => n.CreatedAt).ToListAsync();

        return notifications.Select(n => new NotificationDto(
            n.Id,
            n.Type.ToString(),
            NotificationOutbox.ForType(n.Type),
            n.Channel.ToString(),
            n.Recipient,
            n.Subject,
            n.Body,
            n.Status.ToString(),
            NotificationOutbox.ForStatus(n.Status),
            n.RelatedRef,
            n.CreatedAt
        )).ToList();
    }
}
