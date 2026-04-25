using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SyriaTourism.API.Data;
using SyriaTourism.API.DTOs;
using SyriaTourism.API.Models;

namespace SyriaTourism.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ToursController : ControllerBase
{
    private readonly SyriaTourismDbContext _context;

    public ToursController(SyriaTourismDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<TourDto>>>> GetAll([FromQuery] bool? featured)
    {
        var query = _context.Tours
            .Include(t => t.TourDestinations)
            .ThenInclude(td => td.Destination)
            .Where(t => t.IsActive);

        if (featured.HasValue)
            query = query.Where(t => t.IsFeatured == featured.Value);

        var tours = await query
            .OrderByDescending(t => t.IsFeatured)
            .Select(t => new TourDto
            {
                Id               = t.Id,
                Title            = t.Title,
                TitleAr          = t.TitleAr,
                Description      = t.Description,
                DescriptionAr    = t.DescriptionAr,
                Duration         = t.Duration,
                DurationAr       = t.DurationAr,
                Price            = t.Price,
                Currency         = t.Currency,
                MaxGroupSize     = t.MaxGroupSize,
                ImageUrl         = t.ImageUrl,
                Difficulty       = t.Difficulty,
                IsFeatured       = t.IsFeatured,
                DestinationNames = t.TourDestinations
                    .Select(td => td.Destination!.Name)
                    .ToList()
            })
            .ToListAsync();

        return Ok(ApiResponse<List<TourDto>>.Ok(tours));
    }

   
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<TourDto>>> GetById(int id)
    {
        var tour = await _context.Tours
            .Include(t => t.TourDestinations)
            .ThenInclude(td => td.Destination)
            .Where(t => t.Id == id && t.IsActive)
            .Select(t => new TourDto
            {
                Id               = t.Id,
                Title            = t.Title,
                TitleAr          = t.TitleAr,
                Description      = t.Description,
                DescriptionAr    = t.DescriptionAr,
                Duration         = t.Duration,
                DurationAr       = t.DurationAr,
                Price            = t.Price,
                Currency         = t.Currency,
                MaxGroupSize     = t.MaxGroupSize,
                ImageUrl         = t.ImageUrl,
                Difficulty       = t.Difficulty,
                IsFeatured       = t.IsFeatured,
                DestinationNames = t.TourDestinations
                    .Select(td => td.Destination!.Name)
                    .ToList()
            })
            .FirstOrDefaultAsync();

        if (tour == null)
            return NotFound(ApiResponse<TourDto>.Fail("Tour not found"));

        return Ok(ApiResponse<TourDto>.Ok(tour));
    }
}



[ApiController]
[Route("api/[controller]")]
public class ContactController : ControllerBase
{
    private readonly SyriaTourismDbContext _context;

    public ContactController(SyriaTourismDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<string>>> SendMessage([FromBody] ContactMessageDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<string>.Fail("Invalid message data"));

        var message = new ContactMessage
        {
            FullName = dto.FullName,
            Email    = dto.Email,
            Phone    = dto.Phone,
            Subject  = dto.Subject,
            Message  = dto.Message
        };

        _context.ContactMessages.Add(message);
        await _context.SaveChangesAsync();

        return Ok(ApiResponse<string>.Ok("Message sent", "Your message has been received. We will contact you soon!"));
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<List<object>>>> GetMessages()
    {
        var messages = await _context.ContactMessages
            .OrderByDescending(m => m.CreatedAt)
            .Select(m => (object)new
            {
                m.Id, m.FullName, m.Email, m.Phone,
                m.Subject, m.Message, m.IsRead, m.CreatedAt
            })
            .ToListAsync();

        return Ok(ApiResponse<List<object>>.Ok(messages));
    }

 
    [HttpPost("newsletter")]
    public async Task<ActionResult<ApiResponse<string>>> Subscribe([FromBody] NewsletterDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Email))
            return BadRequest(ApiResponse<string>.Fail("Email is required"));

        var existing = await _context.NewsletterSubscribers
            .FirstOrDefaultAsync(n => n.Email == dto.Email);

        if (existing != null)
            return BadRequest(ApiResponse<string>.Fail("Email already subscribed"));

        _context.NewsletterSubscribers.Add(new NewsletterSubscriber { Email = dto.Email });
        await _context.SaveChangesAsync();

        return Ok(ApiResponse<string>.Ok("Subscribed", "Successfully subscribed to our newsletter!"));
    }
}


[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly SyriaTourismDbContext _context;

    public CategoriesController(SyriaTourismDbContext context)
    {
        _context = context;
    }


    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<object>>>> GetAll()
    {
        var categories = await _context.Categories
            .Select(c => new { c.Id, c.Name, c.NameAr, c.Icon })
            .ToListAsync();

        return Ok(ApiResponse<List<object>>.Ok(categories.Cast<object>().ToList()));
    }
}
