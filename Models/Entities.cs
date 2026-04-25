namespace SyriaTourism.API.Models;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public string? Icon { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<Destination> Destinations { get; set; } = new List<Destination>();
}

public class Destination
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? DescriptionAr { get; set; }
    public string? Location { get; set; }
    public string? LocationAr { get; set; }
    public string? ImageUrl { get; set; }
    public string? Gallery { get; set; }
    public int? CategoryId { get; set; }
    public Category? Category { get; set; }
    public decimal Rating { get; set; } = 0;
    public int ReviewCount { get; set; } = 0;
    public bool IsFeatured { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    public ICollection<TourDestination> TourDestinations { get; set; } = new List<TourDestination>();
}

public class Tour
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string TitleAr { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? DescriptionAr { get; set; }
    public string? Duration { get; set; }
    public string? DurationAr { get; set; }
    public decimal? Price { get; set; }
    public string Currency { get; set; } = "USD";
    public int MaxGroupSize { get; set; } = 20;
    public string? ImageUrl { get; set; }
    public string? Difficulty { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsFeatured { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<TourDestination> TourDestinations { get; set; } = new List<TourDestination>();
}

public class TourDestination
{
    public int TourId { get; set; }
    public Tour? Tour { get; set; }
    public int DestinationId { get; set; }
    public Destination? Destination { get; set; }
}

public class Review
{
    public int Id { get; set; }
    public int? DestinationId { get; set; }
    public Destination? Destination { get; set; }
    public string? VisitorName { get; set; }
    public string? Country { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class ContactMessage
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Subject { get; set; }
    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class NewsletterSubscriber
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public DateTime SubscribedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
}
