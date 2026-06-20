using Microsoft.EntityFrameworkCore;
using RealEstate.Application.DTOs;
using RealEstate.Application.Interfaces;
using RealEstate.Core.Entities;
using RealEstate.Core.Enums;
using RealEstate.Infrastructure.Data;

namespace RealEstate.Application.Services;

public class PropertyService(ApplicationDbContext db) : IPropertyService
{
    private IQueryable<Property> BaseQuery() => db.Properties
        .Include(p => p.Images)
        .Include(p => p.PropertyAmenities).ThenInclude(pa => pa.Amenity);

    public async Task<PagedResult<PropertyDto>> SearchAsync(PropertySearchDto dto, int? userId = null)
    {
        var q = BaseQuery().Where(p => p.IsActive);
        if (!string.IsNullOrWhiteSpace(dto.Keyword))
            q = q.Where(p => p.Title.Contains(dto.Keyword) || p.Description.Contains(dto.Keyword) || p.Address.Contains(dto.Keyword) || p.City.Contains(dto.Keyword));
        if (!string.IsNullOrWhiteSpace(dto.City)) q = q.Where(p => p.City.Contains(dto.City));
        if (!string.IsNullOrWhiteSpace(dto.PropertyType) && Enum.TryParse<PropertyType>(dto.PropertyType, true, out var pt)) q = q.Where(p => p.PropertyType == pt);
        if (!string.IsNullOrWhiteSpace(dto.Purpose) && Enum.TryParse<PropertyPurpose>(dto.Purpose, true, out var pu)) q = q.Where(p => p.Purpose == pu);
        if (dto.MinPrice.HasValue) q = q.Where(p => p.Price >= dto.MinPrice.Value);
        if (dto.MaxPrice.HasValue) q = q.Where(p => p.Price <= dto.MaxPrice.Value);
        if (dto.MinArea.HasValue) q = q.Where(p => p.AreaSqFt >= dto.MinArea.Value);
        if (dto.MaxArea.HasValue) q = q.Where(p => p.AreaSqFt <= dto.MaxArea.Value);
        if (dto.Bedrooms.HasValue) q = q.Where(p => p.Bedrooms >= dto.Bedrooms.Value);
        if (dto.Bathrooms.HasValue) q = q.Where(p => p.Bathrooms >= dto.Bathrooms.Value);

        q = dto.SortBy?.ToLower() switch
        {
            "price" => dto.SortOrder == "desc" ? q.OrderByDescending(p => p.Price) : q.OrderBy(p => p.Price),
            "area" => dto.SortOrder == "desc" ? q.OrderByDescending(p => p.AreaSqFt) : q.OrderBy(p => p.AreaSqFt),
            "views" => q.OrderByDescending(p => p.ViewCount),
            _ => q.OrderByDescending(p => p.CreatedDate)
        };

        var total = await q.CountAsync();
        var items = await q.Skip((dto.Page - 1) * dto.PageSize).Take(dto.PageSize).ToListAsync();
        var favIds = userId.HasValue ? await db.Favorites.Where(f => f.UserId == userId.Value).Select(f => f.PropertyId).ToListAsync() : new();
        return new PagedResult<PropertyDto> { Items = items.Select(p => MapToDto(p, favIds)).ToList(), TotalCount = total, Page = dto.Page, PageSize = dto.PageSize };
    }

    public async Task<PropertyDto?> GetBySlugAsync(string slug, int? userId = null)
    {
        var p = await BaseQuery().FirstOrDefaultAsync(p => p.Slug == slug);
        if (p == null) return null;
        var favIds = userId.HasValue ? await db.Favorites.Where(f => f.UserId == userId.Value).Select(f => f.PropertyId).ToListAsync() : new();
        return MapToDto(p, favIds);
    }

    public async Task<PropertyDto?> GetByIdAsync(int id, int? userId = null)
    {
        var p = await BaseQuery().FirstOrDefaultAsync(p => p.Id == id);
        if (p == null) return null;
        var favIds = userId.HasValue ? await db.Favorites.Where(f => f.UserId == userId.Value).Select(f => f.PropertyId).ToListAsync() : new();
        return MapToDto(p, favIds);
    }

    public async Task<List<PropertyDto>> GetFeaturedAsync(int? userId = null)
    {
        var items = await BaseQuery().Where(p => p.IsFeatured && p.IsActive).OrderByDescending(p => p.CreatedDate).Take(8).ToListAsync();
        var favIds = userId.HasValue ? await db.Favorites.Where(f => f.UserId == userId.Value).Select(f => f.PropertyId).ToListAsync() : new();
        return items.Select(p => MapToDto(p, favIds)).ToList();
    }

    public async Task<List<PropertyDto>> GetLatestAsync(int count = 8, int? userId = null)
    {
        var items = await BaseQuery().Where(p => p.IsActive).OrderByDescending(p => p.CreatedDate).Take(count).ToListAsync();
        var favIds = userId.HasValue ? await db.Favorites.Where(f => f.UserId == userId.Value).Select(f => f.PropertyId).ToListAsync() : new();
        return items.Select(p => MapToDto(p, favIds)).ToList();
    }

    public async Task<PropertyDto> CreateAsync(CreatePropertyDto dto)
    {
        var slug = GenerateSlug(dto.Title);
        var baseSlug = slug;
        int c = 1;
        while (await db.Properties.AnyAsync(p => p.Slug == slug)) slug = $"{baseSlug}-{c++}";
        var prop = new Property
        {
            Title = dto.Title, Slug = slug, Description = dto.Description, Price = dto.Price,
            AreaSqFt = dto.AreaSqFt, PropertyType = dto.PropertyType, Purpose = dto.Purpose,
            Bedrooms = dto.Bedrooms, Bathrooms = dto.Bathrooms, Parking = dto.Parking,
            Address = dto.Address, City = dto.City, State = dto.State, Country = dto.Country,
            Pincode = dto.Pincode, GoogleMapsUrl = dto.GoogleMapsUrl,
            Latitude = ExtractLat(dto.GoogleMapsUrl), Longitude = ExtractLng(dto.GoogleMapsUrl),
            IsFeatured = dto.IsFeatured, IsActive = true
        };
        db.Properties.Add(prop);
        await db.SaveChangesAsync();
        foreach (var aid in dto.AmenityIds)
            db.PropertyAmenities.Add(new PropertyAmenity { PropertyId = prop.Id, AmenityId = aid });
        await db.SaveChangesAsync();
        return (await GetByIdAsync(prop.Id))!;
    }

    public async Task<PropertyDto?> UpdateAsync(int id, UpdatePropertyDto dto)
    {
        var prop = await db.Properties.Include(p => p.PropertyAmenities).FirstOrDefaultAsync(p => p.Id == id);
        if (prop == null) return null;
        prop.Title = dto.Title; prop.Description = dto.Description; prop.Price = dto.Price;
        prop.AreaSqFt = dto.AreaSqFt; prop.PropertyType = dto.PropertyType; prop.Purpose = dto.Purpose;
        prop.Bedrooms = dto.Bedrooms; prop.Bathrooms = dto.Bathrooms; prop.Parking = dto.Parking;
        prop.Address = dto.Address; prop.City = dto.City; prop.State = dto.State; prop.Country = dto.Country;
        prop.Pincode = dto.Pincode; prop.GoogleMapsUrl = dto.GoogleMapsUrl;
        prop.Latitude = ExtractLat(dto.GoogleMapsUrl); prop.Longitude = ExtractLng(dto.GoogleMapsUrl);
        prop.IsFeatured = dto.IsFeatured; prop.IsActive = dto.IsActive; prop.UpdatedDate = DateTime.UtcNow;
        db.PropertyAmenities.RemoveRange(prop.PropertyAmenities);
        foreach (var aid in dto.AmenityIds)
            db.PropertyAmenities.Add(new PropertyAmenity { PropertyId = prop.Id, AmenityId = aid });
        await db.SaveChangesAsync();
        return await GetByIdAsync(id);
    }

    public async Task<bool> DeleteAsync(int id) { var p = await db.Properties.FindAsync(id); if (p == null) return false; db.Properties.Remove(p); await db.SaveChangesAsync(); return true; }
    public async Task<bool> ToggleStatusAsync(int id) { var p = await db.Properties.FindAsync(id); if (p == null) return false; p.IsActive = !p.IsActive; await db.SaveChangesAsync(); return true; }
    public async Task<bool> ToggleFeaturedAsync(int id) { var p = await db.Properties.FindAsync(id); if (p == null) return false; p.IsFeatured = !p.IsFeatured; await db.SaveChangesAsync(); return true; }

    public async Task RecordViewAsync(int propertyId, string? ip)
    {
        var prop = await db.Properties.FindAsync(propertyId);
        if (prop == null) return;
        prop.ViewCount++;
        db.PropertyViews.Add(new PropertyView { PropertyId = propertyId, IpAddress = ip, ViewedDate = DateTime.UtcNow });
        await db.SaveChangesAsync();
    }

    public async Task<bool> AddImageAsync(int propertyId, string imagePath)
    {
        var prop = await db.Properties.FindAsync(propertyId);
        if (prop == null) return false;
        var hasThumb = await db.PropertyImages.AnyAsync(i => i.PropertyId == propertyId && i.IsThumbnail);
        var order = await db.PropertyImages.Where(i => i.PropertyId == propertyId).CountAsync();
        db.PropertyImages.Add(new PropertyImage { PropertyId = propertyId, ImagePath = imagePath, IsThumbnail = !hasThumb, DisplayOrder = order });
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteImageAsync(int imageId)
    {
        var img = await db.PropertyImages.FindAsync(imageId);
        if (img == null) return false;
        var wasThumb = img.IsThumbnail;
        db.PropertyImages.Remove(img);
        await db.SaveChangesAsync();
        if (wasThumb)
        {
            var next = await db.PropertyImages.Where(i => i.PropertyId == img.PropertyId).OrderBy(i => i.DisplayOrder).FirstOrDefaultAsync();
            if (next != null) { next.IsThumbnail = true; await db.SaveChangesAsync(); }
        }
        return true;
    }

    public async Task<bool> SetThumbnailAsync(int imageId)
    {
        var img = await db.PropertyImages.FindAsync(imageId);
        if (img == null) return false;
        var others = await db.PropertyImages.Where(i => i.PropertyId == img.PropertyId).ToListAsync();
        foreach (var o in others) o.IsThumbnail = o.Id == imageId;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ReorderImagesAsync(List<int> imageIds)
    {
        for (int i = 0; i < imageIds.Count; i++)
        {
            var img = await db.PropertyImages.FindAsync(imageIds[i]);
            if (img != null) img.DisplayOrder = i;
        }
        await db.SaveChangesAsync();
        return true;
    }

    private static PropertyDto MapToDto(Property p, List<int> favIds) => new()
    {
        Id = p.Id, Title = p.Title, Slug = p.Slug, Description = p.Description, Price = p.Price,
        AreaSqFt = p.AreaSqFt, PropertyType = p.PropertyType.ToString(), Purpose = p.Purpose.ToString(),
        Bedrooms = p.Bedrooms, Bathrooms = p.Bathrooms, Parking = p.Parking,
        Address = p.Address, City = p.City, State = p.State, Country = p.Country, Pincode = p.Pincode,
        GoogleMapsUrl = p.GoogleMapsUrl, Latitude = p.Latitude, Longitude = p.Longitude,
        IsFeatured = p.IsFeatured, IsActive = p.IsActive, ViewCount = p.ViewCount,
        CreatedDate = p.CreatedDate, UpdatedDate = p.UpdatedDate,
        Images = p.Images.OrderBy(i => i.DisplayOrder).Select(i => new PropertyImageDto { Id = i.Id, ImagePath = i.ImagePath, IsThumbnail = i.IsThumbnail, DisplayOrder = i.DisplayOrder }).ToList(),
        Amenities = p.PropertyAmenities.Select(pa => pa.Amenity.Name).ToList(),
        IsFavorite = favIds.Contains(p.Id)
    };

    private static string GenerateSlug(string title) => System.Text.RegularExpressions.Regex.Replace(title.ToLower().Trim(), @"[^a-z0-9\s-]", "").Replace(" ", "-");
    private static double? ExtractLat(string? url) { if (url == null) return null; var m = System.Text.RegularExpressions.Regex.Match(url, @"[-\d.]+,[-\d.]+"); return m.Success ? double.TryParse(m.Value.Split(',')[0], System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var v) ? v : null : null; }
    private static double? ExtractLng(string? url) { if (url == null) return null; var m = System.Text.RegularExpressions.Regex.Match(url, @"[-\d.]+,[-\d.]+"); return m.Success ? double.TryParse(m.Value.Split(',')[1], System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var v) ? v : null : null; }
}
