namespace RealEstate.Application.DTOs;

public class InquiryDto
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public string PropertyTitle { get; set; } = "";
    public string? PropertyThumbnail { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = "";
    public string UserEmail { get; set; } = "";
    public string Status { get; set; } = "";
    public DateTime CreatedDate { get; set; }
    public List<InquiryMessageDto> Messages { get; set; } = new();
}

public class InquiryMessageDto
{
    public int Id { get; set; }
    public string SenderType { get; set; } = "";
    public int SenderId { get; set; }
    public string SenderName { get; set; } = "";
    public string Message { get; set; } = "";
    public DateTime SentDate { get; set; }
}

public record CreateInquiryDto(int PropertyId, string Message);
public record ReplyInquiryDto(string Message);

public class NotificationDto
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Message { get; set; } = "";
    public bool IsRead { get; set; }
    public string? Link { get; set; }
    public DateTime CreatedDate { get; set; }
}

public record CreateContactDto(string Name, string Email, string? Phone, string Subject, string Message);

public class ContactDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string? Phone { get; set; }
    public string Subject { get; set; } = "";
    public string Message { get; set; } = "";
    public bool IsRead { get; set; }
    public DateTime CreatedDate { get; set; }
}

public class DashboardStatsDto
{
    public int TotalProperties { get; set; }
    public int ActiveProperties { get; set; }
    public int TotalUsers { get; set; }
    public int TotalInquiries { get; set; }
    public int FeaturedProperties { get; set; }
    public int TotalViews { get; set; }
    public List<ChartDataDto> MonthlyInquiries { get; set; } = new();
    public List<ChartDataDto> MonthlyViews { get; set; } = new();
    public List<ChartDataDto> PropertyTypeDistribution { get; set; } = new();
}

public class ChartDataDto
{
    public string Label { get; set; } = "";
    public int Value { get; set; }
}
