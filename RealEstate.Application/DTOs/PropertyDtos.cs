using RealEstate.Core.Enums;

namespace RealEstate.Application.DTOs;

public class PropertyDto
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Slug { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal Price { get; set; }
    public double AreaSqFt { get; set; }
    public string PropertyType { get; set; } = "";
    public string Purpose { get; set; } = "";
    public int? Bedrooms { get; set; }
    public int? Bathrooms { get; set; }
    public int? Parking { get; set; }
    public string Address { get; set; } = "";
    public string City { get; set; } = "";
    public string State { get; set; } = "";
    public string Country { get; set; } = "";
    public string? Pincode { get; set; }
    public string? GoogleMapsUrl { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public bool IsFeatured { get; set; }
    public bool IsActive { get; set; }
    public int ViewCount { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime UpdatedDate { get; set; }
    public List<PropertyImageDto> Images { get; set; } = new();
    public List<string> Amenities { get; set; } = new();
    public bool IsFavorite { get; set; }
}

public class PropertyImageDto
{
    public int Id { get; set; }
    public string ImagePath { get; set; } = "";
    public bool IsThumbnail { get; set; }
    public int DisplayOrder { get; set; }
}

public class CreatePropertyDto
{
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal Price { get; set; }
    public double AreaSqFt { get; set; }
    public PropertyType PropertyType { get; set; }
    public PropertyPurpose Purpose { get; set; }
    public int? Bedrooms { get; set; }
    public int? Bathrooms { get; set; }
    public int? Parking { get; set; }
    public string Address { get; set; } = "";
    public string City { get; set; } = "";
    public string State { get; set; } = "";
    public string Country { get; set; } = "India";
    public string? Pincode { get; set; }
    public string? GoogleMapsUrl { get; set; }
    public bool IsFeatured { get; set; }
    public List<int> AmenityIds { get; set; } = new();
}

public class UpdatePropertyDto : CreatePropertyDto
{
    public bool IsActive { get; set; }
}

public class PropertySearchDto
{
    public string? Keyword { get; set; }
    public string? City { get; set; }
    public string? PropertyType { get; set; }
    public string? Purpose { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public double? MinArea { get; set; }
    public double? MaxArea { get; set; }
    public int? Bedrooms { get; set; }
    public int? Bathrooms { get; set; }
    public string? SortBy { get; set; }
    public string? SortOrder { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 12;
}

public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
}
