using Microsoft.EntityFrameworkCore;
using RealEstate.Core.Entities;
using RealEstate.Core.Enums;

namespace RealEstate.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        await context.Database.MigrateAsync();

        if (!context.Users.Any())
        {
            context.Users.AddRange(
                new User { Name = "Admin User", Email = "admin@futurecity.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"), Role = UserRole.Admin, IsActive = true },
                new User { Name = "Demo User", Email = "user@demo.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("User@123"), Role = UserRole.User, IsActive = true }
            );
            await context.SaveChangesAsync();
        }

        if (!context.Amenities.Any())
        {
            context.Amenities.AddRange(
                new Amenity { Name = "Swimming Pool", Icon = "🏊" },
                new Amenity { Name = "Gymnasium", Icon = "🏋️" },
                new Amenity { Name = "Parking", Icon = "🚗" },
                new Amenity { Name = "Security", Icon = "🔒" },
                new Amenity { Name = "Elevator", Icon = "🛗" },
                new Amenity { Name = "Power Backup", Icon = "⚡" },
                new Amenity { Name = "Garden", Icon = "🌿" },
                new Amenity { Name = "Club House", Icon = "🏠" },
                new Amenity { Name = "Wi-Fi", Icon = "📶" },
                new Amenity { Name = "Air Conditioning", Icon = "❄️" },
                new Amenity { Name = "Modular Kitchen", Icon = "🍳" },
                new Amenity { Name = "CCTV", Icon = "📹" }
            );
            await context.SaveChangesAsync();
        }

        if (!context.Properties.Any())
        {
            var amenityIds = await context.Amenities.Select(a => a.Id).ToListAsync();
            var properties = GetSeedProperties();
            context.Properties.AddRange(properties);
            await context.SaveChangesAsync();

            var rnd = new Random(42);
            foreach (var prop in properties)
            {
                var selectedAmenities = amenityIds.OrderBy(_ => rnd.Next()).Take(rnd.Next(4, 9)).ToList();
                foreach (var aid in selectedAmenities)
                    context.PropertyAmenities.Add(new PropertyAmenity { PropertyId = prop.Id, AmenityId = aid });
            }
            await context.SaveChangesAsync();
        }
    }

    private static List<Property> GetSeedProperties()
    {
        var props = new List<(string title, string area, string address, PropertyType type, PropertyPurpose purpose, decimal price, double sqft, int? beds, int? baths, int? park, double lat, double lng, string mapsUrl, bool featured)>
        {
            ("Luxurious 4BHK Villa in Prahlad Nagar","Prahlad Nagar","15, Prahlad Nagar Society, Ahmedabad",PropertyType.Villa,PropertyPurpose.Sale,18500000,3200,4,4,2,23.0332,72.5052,"https://maps.google.com/?q=23.0332,72.5052",true),
            ("Premium 3BHK Apartment on SG Highway","SG Highway","Tower B, Shivalik Heights, SG Highway",PropertyType.Apartment,PropertyPurpose.Sale,9800000,1850,3,3,2,23.0469,72.5051,"https://maps.google.com/?q=23.0469,72.5051",true),
            ("Spacious 2BHK Flat in Bopal","Bopal","Shyamal Row Houses, Bopal",PropertyType.Apartment,PropertyPurpose.Sale,5500000,1100,2,2,1,23.0292,72.4706,"https://maps.google.com/?q=23.0292,72.4706",false),
            ("Modern Studio Apartment in Satellite","Satellite","Orbit Mall Road, Satellite",PropertyType.Apartment,PropertyPurpose.Rent,22000,620,1,1,1,23.0348,72.5196,"https://maps.google.com/?q=23.0348,72.5196",false),
            ("Commercial Office Space in Bodakdev","Bodakdev","Iscon Emporio, Bodakdev",PropertyType.Office,PropertyPurpose.Rent,75000,2200,null,2,4,23.0505,72.5226,"https://maps.google.com/?q=23.0505,72.5226",true),
            ("3BHK Penthouse in Thaltej","Thaltej","Sky Vista, Thaltej Road",PropertyType.Penthouse,PropertyPurpose.Sale,22000000,4100,3,4,3,23.0603,72.5016,"https://maps.google.com/?q=23.0603,72.5016",true),
            ("2BHK Apartment in South Bopal","South Bopal","Green Valley, South Bopal",PropertyType.Apartment,PropertyPurpose.Sale,6200000,1250,2,2,1,23.0193,72.4738,"https://maps.google.com/?q=23.0193,72.4738",false),
            ("Retail Shop in Navrangpura","Navrangpura","CG Road, Navrangpura",PropertyType.Shop,PropertyPurpose.Rent,45000,800,null,1,2,23.0375,72.5619,"https://maps.google.com/?q=23.0375,72.5619",false),
            ("Residential Plot in Gota","Gota","Plot 42, Gota Township",PropertyType.Land,PropertyPurpose.Sale,4500000,3000,null,null,null,23.1013,72.5461,"https://maps.google.com/?q=23.1013,72.5461",false),
            ("4BHK Bungalow in Vastrapur","Vastrapur","Near Vastrapur Lake, Ahmedabad",PropertyType.Villa,PropertyPurpose.Sale,24000000,4500,4,4,4,23.0394,72.5290,"https://maps.google.com/?q=23.0394,72.5290",true),
            ("1BHK Flat for Rent in Chandkheda","Chandkheda","Shalby Road, Chandkheda",PropertyType.Apartment,PropertyPurpose.Rent,10000,550,1,1,1,23.1193,72.5855,"https://maps.google.com/?q=23.1193,72.5855",false),
            ("Luxury 3BHK Apartment in Science City","Science City","Pinnacle Business Park, Science City Rd",PropertyType.Apartment,PropertyPurpose.Sale,12500000,2100,3,3,2,23.0413,72.5186,"https://maps.google.com/?q=23.0413,72.5186",true),
            ("Commercial Shop in Maninagar","Maninagar","Station Road, Maninagar",PropertyType.Shop,PropertyPurpose.Sale,3200000,400,null,1,1,22.9954,72.6139,"https://maps.google.com/?q=22.9954,72.6139",false),
            ("2BHK Flat in Nikol","Nikol","Vikas Nagar, Nikol",PropertyType.Apartment,PropertyPurpose.Sale,4800000,950,2,2,1,23.0503,72.6571,"https://maps.google.com/?q=23.0503,72.6571",false),
            ("Furnished Office in Prahlad Nagar","Prahlad Nagar","Pinnacle Corporate House, Prahlad Nagar",PropertyType.Office,PropertyPurpose.Rent,120000,3500,null,4,6,23.0319,72.5037,"https://maps.google.com/?q=23.0319,72.5037",false),
            ("3BHK Villa in Bopal","Bopal","Shivalik Bungalows, Bopal",PropertyType.Villa,PropertyPurpose.Sale,15000000,2800,3,3,2,23.0301,72.4712,"https://maps.google.com/?q=23.0301,72.4712",false),
            ("Studio Flat for Rent in Satellite","Satellite","Pakwan Cross Road, Satellite",PropertyType.Apartment,PropertyPurpose.Rent,18000,500,1,1,1,23.0356,72.5189,"https://maps.google.com/?q=23.0356,72.5189",false),
            ("2BHK Apartment in Thaltej","Thaltej","Thaltej Skyline, Ahmedabad",PropertyType.Apartment,PropertyPurpose.Sale,7500000,1350,2,2,2,23.0595,72.5019,"https://maps.google.com/?q=23.0595,72.5019",false),
            ("Land Plot in Chandkheda","Chandkheda","Plot 8, ONGC Colony, Chandkheda",PropertyType.Land,PropertyPurpose.Sale,3800000,4000,null,null,null,23.1201,72.5842,"https://maps.google.com/?q=23.1201,72.5842",false),
            ("4BHK Penthouse in Bodakdev","Bodakdev","The Grand, Bodakdev",PropertyType.Penthouse,PropertyPurpose.Sale,32000000,5200,4,5,4,23.0511,72.5221,"https://maps.google.com/?q=23.0511,72.5221",true),
            ("2BHK Apartment in Navrangpura","Navrangpura","Ellisbridge, Navrangpura",PropertyType.Apartment,PropertyPurpose.Sale,6800000,1150,2,2,1,23.0388,72.5628,"https://maps.google.com/?q=23.0388,72.5628",false),
            ("Commercial Plot in Gota","Gota","Commercial Zone, Gota",PropertyType.Land,PropertyPurpose.Sale,8500000,6000,null,null,null,23.1018,72.5468,"https://maps.google.com/?q=23.1018,72.5468",false),
            ("3BHK Apartment in Maninagar","Maninagar","Lalbaug Society, Maninagar",PropertyType.Apartment,PropertyPurpose.Sale,5900000,1300,3,2,1,22.9961,72.6147,"https://maps.google.com/?q=22.9961,72.6147",false),
            ("Warehouse in Nikol","Nikol","GIDC, Nikol",PropertyType.Commercial,PropertyPurpose.Rent,85000,8000,null,2,10,23.0512,72.6578,"https://maps.google.com/?q=23.0512,72.6578",false),
            ("1BHK Flat in Vastrapur","Vastrapur","Vastrapur Circle, Ahmedabad",PropertyType.Apartment,PropertyPurpose.Rent,14000,620,1,1,1,23.0401,72.5296,"https://maps.google.com/?q=23.0401,72.5296",false),
            ("5BHK Luxury Villa in SG Highway","SG Highway","Karnavati Club Road, SG Highway",PropertyType.Villa,PropertyPurpose.Sale,45000000,7200,5,6,6,23.0472,72.5059,"https://maps.google.com/?q=23.0472,72.5059",true),
            ("3BHK Apartment in Science City","Science City","Iscon Heights, Science City",PropertyType.Apartment,PropertyPurpose.Sale,11000000,1950,3,3,2,23.0419,72.5192,"https://maps.google.com/?q=23.0419,72.5192",false),
            ("Shop for Sale in Thaltej","Thaltej","Thaltej Crossroads, Ahmedabad",PropertyType.Shop,PropertyPurpose.Sale,4200000,600,null,1,2,23.0601,72.5022,"https://maps.google.com/?q=23.0601,72.5022",false),
            ("2BHK Flat in Prahlad Nagar","Prahlad Nagar","Avadh Viceroy, Prahlad Nagar",PropertyType.Apartment,PropertyPurpose.Sale,8200000,1300,2,2,1,23.0328,72.5049,"https://maps.google.com/?q=23.0328,72.5049",false),
            ("Office Suite in Satellite","Satellite","Navkar Corporate House, Satellite",PropertyType.Office,PropertyPurpose.Rent,55000,1800,null,3,4,23.0352,72.5202,"https://maps.google.com/?q=23.0352,72.5202",false),
            ("4BHK Duplex in Bopal","Bopal","Shivalik Duplex, Bopal",PropertyType.Residential,PropertyPurpose.Sale,16500000,3400,4,4,3,23.0295,72.4709,"https://maps.google.com/?q=23.0295,72.4709",false),
            ("1BHK Apartment in Bodakdev","Bodakdev","Bodakdev Skyline, Ahmedabad",PropertyType.Apartment,PropertyPurpose.Rent,16000,580,1,1,1,23.0508,72.5229,"https://maps.google.com/?q=23.0508,72.5229",false),
            ("3BHK Villa in South Bopal","South Bopal","Green Meadows, South Bopal",PropertyType.Villa,PropertyPurpose.Sale,17500000,3100,3,3,2,23.0196,72.4741,"https://maps.google.com/?q=23.0196,72.4741",false),
            ("Commercial Office in Gota","Gota","Gota Business Centre",PropertyType.Office,PropertyPurpose.Rent,35000,1200,null,2,3,23.1021,72.5472,"https://maps.google.com/?q=23.1021,72.5472",false),
            ("2BHK Flat in Chandkheda","Chandkheda","Chandkheda Ring Road",PropertyType.Apartment,PropertyPurpose.Sale,4200000,920,2,2,1,23.1195,72.5849,"https://maps.google.com/?q=23.1195,72.5849",false),
            ("Retail Shop in Navrangpura","Navrangpura","Law Garden Area, Navrangpura",PropertyType.Shop,PropertyPurpose.Sale,5500000,700,null,1,2,23.0391,72.5631,"https://maps.google.com/?q=23.0391,72.5631",false),
            ("4BHK Apartment in Vastrapur","Vastrapur","Lake View Tower, Vastrapur",PropertyType.Apartment,PropertyPurpose.Sale,19000000,3600,4,4,4,23.0405,72.5299,"https://maps.google.com/?q=23.0405,72.5299",false),
            ("3BHK Flat in Nikol","Nikol","Shreenath Residency, Nikol",PropertyType.Apartment,PropertyPurpose.Sale,5500000,1200,3,2,1,23.0515,72.6582,"https://maps.google.com/?q=23.0515,72.6582",false),
            ("Plot in Maninagar","Maninagar","Shiv Shakti Society, Maninagar",PropertyType.Land,PropertyPurpose.Sale,2800000,2400,null,null,null,22.9968,72.6151,"https://maps.google.com/?q=22.9968,72.6151",false),
            ("2BHK Apartment in Science City","Science City","Fortune Landmark, Science City Rd",PropertyType.Apartment,PropertyPurpose.Rent,25000,1050,2,2,1,23.0422,72.5198,"https://maps.google.com/?q=23.0422,72.5198",false),
            ("5BHK Penthouse in Prahlad Nagar","Prahlad Nagar","The Platinum, Prahlad Nagar",PropertyType.Penthouse,PropertyPurpose.Sale,55000000,8000,5,6,6,23.0325,72.5041,"https://maps.google.com/?q=23.0325,72.5041",true),
            ("3BHK Flat in SG Highway","SG Highway","Shivalik Sharda, SG Highway",PropertyType.Apartment,PropertyPurpose.Sale,10500000,1900,3,3,2,23.0465,72.5045,"https://maps.google.com/?q=23.0465,72.5045",false),
            ("Office Floor in Thaltej","Thaltej","Mondeal Heights, Thaltej",PropertyType.Office,PropertyPurpose.Rent,180000,5500,null,6,10,23.0598,72.5026,"https://maps.google.com/?q=23.0598,72.5026",true),
            ("2BHK Flat in Gota","Gota","Sanidhya Park, Gota",PropertyType.Apartment,PropertyPurpose.Sale,4600000,980,2,2,1,23.1025,72.5479,"https://maps.google.com/?q=23.1025,72.5479",false),
            ("Villa in Bodakdev","Bodakdev","Golden Palms, Bodakdev",PropertyType.Villa,PropertyPurpose.Sale,28000000,5000,4,5,4,23.0518,72.5235,"https://maps.google.com/?q=23.0518,72.5235",true),
            ("1BHK Flat in Nikol","Nikol","Satyam Complex, Nikol",PropertyType.Apartment,PropertyPurpose.Rent,8500,480,1,1,1,23.0519,72.6586,"https://maps.google.com/?q=23.0519,72.6586",false),
            ("3BHK Apartment in Navrangpura","Navrangpura","Navkar Towers, CG Road",PropertyType.Apartment,PropertyPurpose.Rent,35000,1550,3,2,2,23.0382,72.5625,"https://maps.google.com/?q=23.0382,72.5625",false),
            ("Commercial Plot in Bopal","Bopal","Bopal-Ambli Road",PropertyType.Land,PropertyPurpose.Sale,12000000,8000,null,null,null,23.0298,72.4715,"https://maps.google.com/?q=23.0298,72.4715",false),
            ("2BHK Flat in Chandkheda","Chandkheda","Swami Narayan Nagar, Chandkheda",PropertyType.Apartment,PropertyPurpose.Rent,12000,850,2,1,1,23.1199,72.5853,"https://maps.google.com/?q=23.1199,72.5853",false),
            ("4BHK Row House in Satellite","Satellite","Satellite Society, Ahmedabad",PropertyType.Residential,PropertyPurpose.Sale,21000000,3800,4,4,3,23.0361,72.5206,"https://maps.google.com/?q=23.0361,72.5206",false)
        };

        var images = new[]
        {
            "https://images.unsplash.com/photo-1600596542815-ffad4c1539a9?w=800",
            "https://images.unsplash.com/photo-1600585154340-be6161a56a0c?w=800",
            "https://images.unsplash.com/photo-1568605114967-8130f3a36994?w=800",
            "https://images.unsplash.com/photo-1580587771525-78b9dba3b914?w=800",
            "https://images.unsplash.com/photo-1512917774080-9991f1c4c750?w=800",
            "https://images.unsplash.com/photo-1605276374104-dee2a0ed3cd6?w=800",
            "https://images.unsplash.com/photo-1613490493576-7fde63acd811?w=800",
            "https://images.unsplash.com/photo-1570129477492-45c003edd2be?w=800",
            "https://images.unsplash.com/photo-1560448204-e02f11c3d0e2?w=800",
            "https://images.unsplash.com/photo-1592595896616-c37162298647?w=800"
        };

        var rnd = new Random(42);
        var result = new List<Property>();
        int i = 0;
        foreach (var (title, area, address, type, purpose, price, sqft, beds, baths, park, lat, lng, mapsUrl, featured) in props)
        {
            var slug = title.ToLower().Replace(" ", "-").Replace(",", "").Replace(".", "") + "-" + (i + 1);
            var desc = $"This stunning {title.ToLower()} is located in the prime area of {area}, Ahmedabad. " +
                       $"Offering {sqft} sq.ft of living space, this property features premium finishes and modern amenities. " +
                       $"Ideal for {(purpose == PropertyPurpose.Sale ? "buyers looking for a dream home" : "tenants seeking a quality lifestyle")} " +
                       $"in one of Ahmedabad's most sought-after localities. Well-connected to major IT hubs, schools, hospitals, and shopping centres.";

            var prop = new Property
            {
                Title = title,
                Slug = slug,
                Description = desc,
                Price = price,
                AreaSqFt = sqft,
                PropertyType = type,
                Purpose = purpose,
                Bedrooms = beds,
                Bathrooms = baths,
                Parking = park,
                Address = address,
                City = "Ahmedabad",
                State = "Gujarat",
                Country = "India",
                Pincode = "380" + rnd.Next(50, 60).ToString("D3"),
                GoogleMapsUrl = mapsUrl,
                Latitude = lat,
                Longitude = lng,
                IsFeatured = featured,
                IsActive = true,
                ViewCount = rnd.Next(10, 500),
                CreatedDate = DateTime.UtcNow.AddDays(-rnd.Next(1, 180)),
                UpdatedDate = DateTime.UtcNow.AddDays(-rnd.Next(0, 30))
            };
            prop.Images.Add(new PropertyImage { ImagePath = images[i % images.Length], IsThumbnail = true, DisplayOrder = 0 });
            prop.Images.Add(new PropertyImage { ImagePath = images[(i + 1) % images.Length], IsThumbnail = false, DisplayOrder = 1 });
            prop.Images.Add(new PropertyImage { ImagePath = images[(i + 2) % images.Length], IsThumbnail = false, DisplayOrder = 2 });
            result.Add(prop);
            i++;
        }
        return result;
    }
}
