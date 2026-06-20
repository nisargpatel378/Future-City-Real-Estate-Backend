using RealEstate.Core.Enums;

namespace RealEstate.Core.Entities;

public class Inquiry
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public int UserId { get; set; }
    public InquiryStatus Status { get; set; } = InquiryStatus.Open;
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    // Navigation
    public Property Property { get; set; } = null!;
    public User User { get; set; } = null!;
    public ICollection<InquiryMessage> Messages { get; set; } = new List<InquiryMessage>();
}

public class InquiryMessage
{
    public int Id { get; set; }
    public int InquiryId { get; set; }
    public SenderType SenderType { get; set; }
    public int SenderId { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime SentDate { get; set; } = DateTime.UtcNow;
    public bool IsRead { get; set; } = false;

    // Navigation
    public Inquiry Inquiry { get; set; } = null!;
}
