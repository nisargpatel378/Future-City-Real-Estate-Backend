using RealEstate.Application.DTOs;

namespace RealEstate.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto?> LoginAsync(LoginDto dto);
    Task<AuthResponseDto?> RegisterAsync(RegisterDto dto);
    Task<bool> ForgotPasswordAsync(string email);
    Task<bool> ResetPasswordAsync(ResetPasswordDto dto);
    Task<bool> ChangePasswordAsync(int userId, ChangePasswordDto dto);
}

public interface IUserService
{
    Task<List<UserDto>> GetAllAsync();
    Task<UserDto?> GetByIdAsync(int id);
    Task<UserDto?> UpdateProfileAsync(int id, UpdateProfileDto dto);
    Task<bool> ToggleUserStatusAsync(int id);
    Task<bool> DeleteAsync(int id);
}

public interface IPropertyService
{
    Task<PagedResult<PropertyDto>> SearchAsync(PropertySearchDto dto, int? userId = null);
    Task<PropertyDto?> GetBySlugAsync(string slug, int? userId = null);
    Task<PropertyDto?> GetByIdAsync(int id, int? userId = null);
    Task<List<PropertyDto>> GetFeaturedAsync(int? userId = null);
    Task<List<PropertyDto>> GetLatestAsync(int count = 8, int? userId = null);
    Task<PropertyDto> CreateAsync(CreatePropertyDto dto);
    Task<PropertyDto?> UpdateAsync(int id, UpdatePropertyDto dto);
    Task<bool> DeleteAsync(int id);
    Task<bool> ToggleStatusAsync(int id);
    Task<bool> ToggleFeaturedAsync(int id);
    Task RecordViewAsync(int propertyId, string? ip);
    Task<bool> AddImageAsync(int propertyId, string imagePath);
    Task<bool> DeleteImageAsync(int imageId);
    Task<bool> SetThumbnailAsync(int imageId);
    Task<bool> ReorderImagesAsync(List<int> imageIds);
}

public interface IFavoriteService
{
    Task<List<PropertyDto>> GetUserFavoritesAsync(int userId);
    Task<bool> ToggleFavoriteAsync(int userId, int propertyId);
    Task<bool> IsFavoriteAsync(int userId, int propertyId);
}

public interface IInquiryService
{
    Task<List<InquiryDto>> GetAllAsync();
    Task<List<InquiryDto>> GetUserInquiriesAsync(int userId);
    Task<InquiryDto?> GetByIdAsync(int id);
    Task<InquiryDto> CreateAsync(int userId, CreateInquiryDto dto);
    Task<InquiryMessageDto?> ReplyAsync(int inquiryId, int senderId, bool isAdmin, ReplyInquiryDto dto);
    Task<bool> CloseAsync(int id);
}

public interface INotificationService
{
    Task<List<NotificationDto>> GetUserNotificationsAsync(int userId);
    Task<int> GetUnreadCountAsync(int userId);
    Task<bool> MarkReadAsync(int id, int userId);
    Task<bool> MarkAllReadAsync(int userId);
    Task CreateAsync(int userId, string title, string message, string? link = null);
}

public interface IContactService
{
    Task<bool> SubmitAsync(CreateContactDto dto);
    Task<List<ContactDto>> GetAllAsync();
    Task<bool> MarkReadAsync(int id);
}

public interface IDashboardService
{
    Task<DashboardStatsDto> GetStatsAsync();
}
