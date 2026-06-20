using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate.Application.DTOs;
using RealEstate.Application.Interfaces;
using RealEstate.Infrastructure.Data;

namespace RealEstate.API.Controllers;

[ApiController] [Route("api/[controller]")] [Authorize]
public class FavoritesController(IFavoriteService favs) : ControllerBase
{
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    [HttpGet] public async Task<IActionResult> Get() => Ok(await favs.GetUserFavoritesAsync(UserId));
    [HttpPost("{propertyId}")] public async Task<IActionResult> Toggle(int propertyId) => Ok(new { isFavorite = await favs.ToggleFavoriteAsync(UserId, propertyId) });
}

[ApiController] [Route("api/[controller]")] [Authorize]
public class InquiriesController(IInquiryService inqs) : ControllerBase
{
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private bool IsAdmin => User.IsInRole("Admin");
    [HttpGet] public async Task<IActionResult> Get() => IsAdmin ? Ok(await inqs.GetAllAsync()) : Ok(await inqs.GetUserInquiriesAsync(UserId));
    [HttpGet("{id}")] public async Task<IActionResult> GetById(int id) => await inqs.GetByIdAsync(id) is var r && r != null ? Ok(r) : NotFound();
    [HttpPost] public async Task<IActionResult> Create(CreateInquiryDto dto) => Ok(await inqs.CreateAsync(UserId, dto));
    [HttpPost("{id}/reply")] public async Task<IActionResult> Reply(int id, ReplyInquiryDto dto) => Ok(await inqs.ReplyAsync(id, UserId, IsAdmin, dto));
    [Authorize(Roles="Admin")] [HttpPatch("{id}/close")] public async Task<IActionResult> Close(int id) => Ok(await inqs.CloseAsync(id));
}

[ApiController] [Route("api/[controller]")] [Authorize]
public class NotificationsController(INotificationService notifs) : ControllerBase
{
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    [HttpGet] public async Task<IActionResult> Get() => Ok(await notifs.GetUserNotificationsAsync(UserId));
    [HttpGet("unread-count")] public async Task<IActionResult> UnreadCount() => Ok(new { count = await notifs.GetUnreadCountAsync(UserId) });
    [HttpPatch("{id}/read")] public async Task<IActionResult> MarkRead(int id) => Ok(await notifs.MarkReadAsync(id, UserId));
    [HttpPatch("read-all")] public async Task<IActionResult> MarkAllRead() => Ok(await notifs.MarkAllReadAsync(UserId));
}

[ApiController] [Route("api/[controller]")]
public class ContactController(IContactService contact) : ControllerBase
{
    [HttpPost] public async Task<IActionResult> Submit(CreateContactDto dto) => Ok(await contact.SubmitAsync(dto));
    [Authorize(Roles="Admin")] [HttpGet] public async Task<IActionResult> GetAll() => Ok(await contact.GetAllAsync());
    [Authorize(Roles="Admin")] [HttpPatch("{id}/read")] public async Task<IActionResult> MarkRead(int id) => Ok(await contact.MarkReadAsync(id));
}

[ApiController] [Route("api/[controller]")] [Authorize(Roles="Admin")]
public class DashboardController(IDashboardService dashboard) : ControllerBase
{
    [HttpGet("stats")] public async Task<IActionResult> Stats() => Ok(await dashboard.GetStatsAsync());
}

[ApiController] [Route("api/[controller]")]
public class AmenitiesController(ApplicationDbContext db) : ControllerBase
{
    [HttpGet] public IActionResult Get() => Ok(db.Amenities.Select(a => new { a.Id, a.Name, a.Icon }).ToList());
}
