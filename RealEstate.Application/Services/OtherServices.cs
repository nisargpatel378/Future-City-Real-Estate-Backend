using Microsoft.EntityFrameworkCore;
using RealEstate.Application.DTOs;
using RealEstate.Application.Interfaces;
using RealEstate.Core.Entities;
using RealEstate.Core.Enums;
using RealEstate.Infrastructure.Data;

namespace RealEstate.Application.Services;

public class UserService(ApplicationDbContext db) : IUserService
{
    public async Task<List<UserDto>> GetAllAsync() => await db.Users.Select(u => Map(u)).ToListAsync();
    public async Task<UserDto?> GetByIdAsync(int id) { var u = await db.Users.FindAsync(id); return u == null ? null : Map(u); }
    public async Task<UserDto?> UpdateProfileAsync(int id, UpdateProfileDto dto)
    {
        var u = await db.Users.FindAsync(id);
        if (u == null) return null;
        u.Name = dto.Name; u.Phone = dto.Phone; u.UpdatedDate = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return Map(u);
    }
    public async Task<bool> ToggleUserStatusAsync(int id) { var u = await db.Users.FindAsync(id); if (u == null) return false; u.IsActive = !u.IsActive; await db.SaveChangesAsync(); return true; }
    public async Task<bool> DeleteAsync(int id) { var u = await db.Users.FindAsync(id); if (u == null) return false; db.Users.Remove(u); await db.SaveChangesAsync(); return true; }
    private static UserDto Map(User u) => new() { Id = u.Id, Name = u.Name, Email = u.Email, Role = u.Role.ToString(), IsActive = u.IsActive, Phone = u.Phone, ProfileImage = u.ProfileImage, CreatedDate = u.CreatedDate };
}

public class FavoriteService(ApplicationDbContext db) : IFavoriteService
{
    public async Task<List<PropertyDto>> GetUserFavoritesAsync(int userId)
    {
        var favs = await db.Favorites.Where(f => f.UserId == userId)
            .Include(f => f.Property).ThenInclude(p => p.Images)
            .Include(f => f.Property).ThenInclude(p => p.PropertyAmenities).ThenInclude(pa => pa.Amenity)
            .ToListAsync();
        var favIds = favs.Select(f => f.PropertyId).ToList();
        return favs.Select(f => new PropertyDto
        {
            Id = f.Property.Id, Title = f.Property.Title, Slug = f.Property.Slug, Price = f.Property.Price,
            AreaSqFt = f.Property.AreaSqFt, PropertyType = f.Property.PropertyType.ToString(), Purpose = f.Property.Purpose.ToString(),
            Bedrooms = f.Property.Bedrooms, Bathrooms = f.Property.Bathrooms, City = f.Property.City, Address = f.Property.Address,
            IsFeatured = f.Property.IsFeatured, IsActive = f.Property.IsActive, ViewCount = f.Property.ViewCount,
            CreatedDate = f.Property.CreatedDate, UpdatedDate = f.Property.UpdatedDate,
            Images = f.Property.Images.OrderBy(i => i.DisplayOrder).Select(i => new PropertyImageDto { Id = i.Id, ImagePath = i.ImagePath, IsThumbnail = i.IsThumbnail, DisplayOrder = i.DisplayOrder }).ToList(),
            Amenities = f.Property.PropertyAmenities.Select(pa => pa.Amenity.Name).ToList(),
            IsFavorite = true
        }).ToList();
    }
    public async Task<bool> IsFavoriteAsync(int userId, int propertyId) => await db.Favorites.AnyAsync(f => f.UserId == userId && f.PropertyId == propertyId);
    public async Task<bool> ToggleFavoriteAsync(int userId, int propertyId)
    {
        var fav = await db.Favorites.FirstOrDefaultAsync(f => f.UserId == userId && f.PropertyId == propertyId);
        if (fav != null) { db.Favorites.Remove(fav); await db.SaveChangesAsync(); return false; }
        db.Favorites.Add(new Favorite { UserId = userId, PropertyId = propertyId });
        await db.SaveChangesAsync();
        return true;
    }
}

public class InquiryService(ApplicationDbContext db, INotificationService notifSvc) : IInquiryService
{
    public async Task<List<InquiryDto>> GetAllAsync() => (await db.Inquiries.Include(i => i.User).Include(i => i.Property).ThenInclude(p => p.Images).Include(i => i.Messages).OrderByDescending(i => i.CreatedDate).ToListAsync()).Select(Map).ToList();
    public async Task<List<InquiryDto>> GetUserInquiriesAsync(int userId) => (await db.Inquiries.Where(i => i.UserId == userId).Include(i => i.User).Include(i => i.Property).ThenInclude(p => p.Images).Include(i => i.Messages).OrderByDescending(i => i.CreatedDate).ToListAsync()).Select(Map).ToList();
    public async Task<InquiryDto?> GetByIdAsync(int id) { var i = await db.Inquiries.Include(x => x.User).Include(x => x.Property).ThenInclude(p => p.Images).Include(x => x.Messages).FirstOrDefaultAsync(x => x.Id == id); return i == null ? null : Map(i); }

    public async Task<InquiryDto> CreateAsync(int userId, CreateInquiryDto dto)
    {
        var inquiry = new Inquiry { PropertyId = dto.PropertyId, UserId = userId, Status = InquiryStatus.Open };
        db.Inquiries.Add(inquiry);
        await db.SaveChangesAsync();
        db.InquiryMessages.Add(new InquiryMessage { InquiryId = inquiry.Id, SenderType = SenderType.User, SenderId = userId, Message = dto.Message });
        await db.SaveChangesAsync();
        var admins = await db.Users.Where(u => u.Role == UserRole.Admin).ToListAsync();
        foreach (var admin in admins)
            await notifSvc.CreateAsync(admin.Id, "New Inquiry Received", $"A new inquiry was submitted for property #{dto.PropertyId}", $"/admin/inquiries/{inquiry.Id}");
        return (await GetByIdAsync(inquiry.Id))!;
    }

    public async Task<InquiryMessageDto?> ReplyAsync(int inquiryId, int senderId, bool isAdmin, ReplyInquiryDto dto)
    {
        var inquiry = await db.Inquiries.Include(i => i.User).FirstOrDefaultAsync(i => i.Id == inquiryId);
        if (inquiry == null) return null;
        var msg = new InquiryMessage { InquiryId = inquiryId, SenderType = isAdmin ? SenderType.Admin : SenderType.User, SenderId = senderId, Message = dto.Message };
        db.InquiryMessages.Add(msg);
        if (inquiry.Status == InquiryStatus.Open && isAdmin) inquiry.Status = InquiryStatus.InProgress;
        await db.SaveChangesAsync();
        if (isAdmin)
            await notifSvc.CreateAsync(inquiry.UserId, "Admin Replied to Your Inquiry", dto.Message[..Math.Min(100, dto.Message.Length)], $"/inquiries/{inquiryId}");
        var sender = await db.Users.FindAsync(senderId);
        return new InquiryMessageDto { Id = msg.Id, SenderType = msg.SenderType.ToString(), SenderId = senderId, SenderName = sender?.Name ?? "", Message = msg.Message, SentDate = msg.SentDate };
    }

    public async Task<bool> CloseAsync(int id) { var i = await db.Inquiries.FindAsync(id); if (i == null) return false; i.Status = InquiryStatus.Closed; await db.SaveChangesAsync(); return true; }

    private static InquiryDto Map(Inquiry i) => new()
    {
        Id = i.Id, PropertyId = i.PropertyId, PropertyTitle = i.Property.Title,
        PropertyThumbnail = i.Property.Images.FirstOrDefault(img => img.IsThumbnail)?.ImagePath,
        UserId = i.UserId, UserName = i.User.Name, UserEmail = i.User.Email,
        Status = i.Status.ToString(), CreatedDate = i.CreatedDate,
        Messages = i.Messages.OrderBy(m => m.SentDate).Select(m => new InquiryMessageDto { Id = m.Id, SenderType = m.SenderType.ToString(), SenderId = m.SenderId, Message = m.Message, SentDate = m.SentDate }).ToList()
    };
}

public class NotificationService(ApplicationDbContext db) : INotificationService
{
    public async Task<List<NotificationDto>> GetUserNotificationsAsync(int userId) => await db.Notifications.Where(n => n.UserId == userId).OrderByDescending(n => n.CreatedDate).Take(50).Select(n => new NotificationDto { Id = n.Id, Title = n.Title, Message = n.Message, IsRead = n.IsRead, Link = n.Link, CreatedDate = n.CreatedDate }).ToListAsync();
    public async Task<int> GetUnreadCountAsync(int userId) => await db.Notifications.CountAsync(n => n.UserId == userId && !n.IsRead);
    public async Task<bool> MarkReadAsync(int id, int userId) { var n = await db.Notifications.FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId); if (n == null) return false; n.IsRead = true; await db.SaveChangesAsync(); return true; }
    public async Task<bool> MarkAllReadAsync(int userId) { await db.Notifications.Where(n => n.UserId == userId && !n.IsRead).ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true)); return true; }
    public async Task CreateAsync(int userId, string title, string message, string? link = null) { db.Notifications.Add(new Notification { UserId = userId, Title = title, Message = message, Link = link }); await db.SaveChangesAsync(); }
}

public class ContactService(ApplicationDbContext db) : IContactService
{
    public async Task<bool> SubmitAsync(CreateContactDto dto) { db.ContactMessages.Add(new ContactMessage { Name = dto.Name, Email = dto.Email, Phone = dto.Phone, Subject = dto.Subject, Message = dto.Message }); await db.SaveChangesAsync(); return true; }
    public async Task<List<ContactDto>> GetAllAsync() => await db.ContactMessages.OrderByDescending(c => c.CreatedDate).Select(c => new ContactDto { Id = c.Id, Name = c.Name, Email = c.Email, Phone = c.Phone, Subject = c.Subject, Message = c.Message, IsRead = c.IsRead, CreatedDate = c.CreatedDate }).ToListAsync();
    public async Task<bool> MarkReadAsync(int id) { var c = await db.ContactMessages.FindAsync(id); if (c == null) return false; c.IsRead = true; await db.SaveChangesAsync(); return true; }
}

public class DashboardService(ApplicationDbContext db) : IDashboardService
{
    public async Task<DashboardStatsDto> GetStatsAsync()
    {
        var now = DateTime.UtcNow;
        var monthly = Enumerable.Range(0, 6).Select(i => now.AddMonths(-i)).ToList();
        var monthlyInquiries = new List<ChartDataDto>();
        var monthlyViews = new List<ChartDataDto>();
        foreach (var m in monthly.AsEnumerable().Reverse())
        {
            var label = m.ToString("MMM yyyy");
            monthlyInquiries.Add(new ChartDataDto { Label = label, Value = await db.Inquiries.CountAsync(i => i.CreatedDate.Month == m.Month && i.CreatedDate.Year == m.Year) });
            monthlyViews.Add(new ChartDataDto { Label = label, Value = await db.PropertyViews.CountAsync(v => v.ViewedDate.Month == m.Month && v.ViewedDate.Year == m.Year) });
        }
        var typeGroups = await db.Properties.GroupBy(p => p.PropertyType).Select(g => new ChartDataDto { Label = g.Key.ToString(), Value = g.Count() }).ToListAsync();
        return new DashboardStatsDto
        {
            TotalProperties = await db.Properties.CountAsync(),
            ActiveProperties = await db.Properties.CountAsync(p => p.IsActive),
            TotalUsers = await db.Users.CountAsync(u => u.Role == UserRole.User),
            TotalInquiries = await db.Inquiries.CountAsync(),
            FeaturedProperties = await db.Properties.CountAsync(p => p.IsFeatured),
            TotalViews = await db.Properties.SumAsync(p => (int?)p.ViewCount) ?? 0,
            MonthlyInquiries = monthlyInquiries,
            MonthlyViews = monthlyViews,
            PropertyTypeDistribution = typeGroups
        };
    }
}
