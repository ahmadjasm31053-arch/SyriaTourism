using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SyriaTourism.API.Data;
using SyriaTourism.API.DTOs;
using SyriaTourism.API.Models;

namespace SyriaTourism.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DestinationsController : ControllerBase
{
    private readonly SyriaTourismDbContext _context;

    public DestinationsController(SyriaTourismDbContext context)
    {
        _context = context;
    }


    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<DestinationDto>>>> GetAll(
        [FromQuery] int? categoryId,
        [FromQuery] bool? featured,
        [FromQuery] string? search)
    {
        var query = _context.Destinations
            .Include(d => d.Category)
            .Where(d => d.IsActive);

        if (categoryId.HasValue)
            query = query.Where(d => d.CategoryId == categoryId.Value);

        if (featured.HasValue)
            query = query.Where(d => d.IsFeatured == featured.Value);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(d =>
                d.Name.Contains(search) ||
                d.NameAr.Contains(search) ||
                d.Location!.Contains(search));

        var destinations = await query
            .OrderByDescending(d => d.IsFeatured)
            .ThenByDescending(d => d.Rating)
            .Select(d => new DestinationDto
            {
                Id = d.Id,
                Name = d.Name,
                NameAr = d.NameAr,
                Description = d.Description,
                DescriptionAr = d.DescriptionAr,
                Location = d.Location,
                LocationAr = d.LocationAr,
                ImageUrl = d.ImageUrl,
                CategoryId = d.CategoryId,
                CategoryName = d.Category != null ? d.Category.Name : null,
                CategoryNameAr = d.Category != null ? d.Category.NameAr : null,
                Rating = d.Rating,
                ReviewCount = d.ReviewCount,
                IsFeatured = d.IsFeatured,
                Latitude = d.Latitude,
                Longitude = d.Longitude
            })
            .ToListAsync();

        return Ok(ApiResponse<List<DestinationDto>>.Ok(destinations));
    }

    
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<DestinationDto>>> GetById(int id)
    {
        var destination = await _context.Destinations
            .Include(d => d.Category)
            .Where(d => d.Id == id && d.IsActive)
            .Select(d => new DestinationDto
            {
                Id = d.Id,
                Name = d.Name,
                NameAr = d.NameAr,
                Description = d.Description,
                DescriptionAr = d.DescriptionAr,
                Location = d.Location,
                LocationAr = d.LocationAr,
                ImageUrl = d.ImageUrl,
                CategoryId = d.CategoryId,
                CategoryName = d.Category != null ? d.Category.Name : null,
                CategoryNameAr = d.Category != null ? d.Category.NameAr : null,
                Rating = d.Rating,
                ReviewCount = d.ReviewCount,
                IsFeatured = d.IsFeatured,
                Latitude = d.Latitude,
                Longitude = d.Longitude
            })
            .FirstOrDefaultAsync();

        if (destination == null)
            return NotFound(ApiResponse<DestinationDto>.Fail("Destination not found"));

        return Ok(ApiResponse<DestinationDto>.Ok(destination));
    }


    [HttpGet("{id}/reviews")]
    public async Task<ActionResult<ApiResponse<List<ReviewDto>>>> GetReviews(int id)
    {
        var reviews = await _context.Reviews
            .Where(r => r.DestinationId == id)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new ReviewDto
            {
                Id = r.Id,
                VisitorName = r.VisitorName,
                Country = r.Country,
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAt = r.CreatedAt
            })
            .ToListAsync();

        return Ok(ApiResponse<List<ReviewDto>>.Ok(reviews));
    }

    [HttpPost("{id}/reviews")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<ReviewDto>>> AddReview(int id, [FromBody] CreateReviewDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<ReviewDto>.Fail("Invalid review data"));

        var destination = await _context.Destinations.FindAsync(id);
        if (destination == null)
            return NotFound(ApiResponse<ReviewDto>.Fail("Destination not found"));

       
        if (dto.Rating < 1 || dto.Rating > 5)
            return BadRequest(ApiResponse<ReviewDto>.Fail("Rating must be between 1 and 5"));

        var review = new Review
        {
            DestinationId = id,
            VisitorName   = dto.VisitorName,
            Country       = dto.Country,
            Rating        = dto.Rating,
            Comment       = dto.Comment
        };

        _context.Reviews.Add(review);

        var allRatings = await _context.Reviews
            .Where(r => r.DestinationId == id)
            .Select(r => r.Rating)
            .ToListAsync();

        allRatings.Add(dto.Rating);
        destination.Rating      = (decimal)allRatings.Average();
        destination.ReviewCount = allRatings.Count;

        await _context.SaveChangesAsync();

        return Ok(ApiResponse<ReviewDto>.Ok(new ReviewDto
        {
            Id          = review.Id,
            VisitorName = review.VisitorName,
            Country     = review.Country,
            Rating      = review.Rating,
            Comment     = review.Comment,
            CreatedAt   = review.CreatedAt
        }, "Review added successfully"));
    }
}
