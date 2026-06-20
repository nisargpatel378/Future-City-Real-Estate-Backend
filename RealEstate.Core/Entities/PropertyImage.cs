namespace RealEstate.Core.Entities;

public class PropertyImage
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public string ImagePath { get; set; } = string.Empty;
    public bool IsThumbnail { get; set; } = false;
    public int DisplayOrder { get; set; } = 0;
    public DateTime UploadedDate { get; set; } = DateTime.UtcNow;

    // Navigation
    public Property Property { get; set; } = null!;
}

public class Amenity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Icon { get; set; }

    // Navigation
    public ICollection<PropertyAmenity> PropertyAmenities { get; set; } = new List<PropertyAmenity>();
}

public class PropertyAmenity
{
    public int PropertyId { get; set; }
    public int AmenityId { get; set; }

    // Navigation
    public Property Property { get; set; } = null!;
    public Amenity Amenity { get; set; } = null!;
}
