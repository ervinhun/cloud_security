
using Api.Contracts;
using DataAccess;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ImagesController : ControllerBase
{
    private readonly IS3Service _s3Service;
    private readonly AppDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public ImagesController(IS3Service s3Service, AppDbContext context, UserManager<IdentityUser> userManager)
    {
        _s3Service = s3Service;
        _context = context;
        _userManager = userManager;
    }

    [HttpPost("upload")]
    public async Task<IActionResult> UploadImage(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("No file uploaded.");
        }

        var key = Guid.NewGuid().ToString();
        await _s3Service.PutObject(key, file.OpenReadStream());

        var image = new Image
        {
            Key = key,
            Timestamp = DateTime.UtcNow
        };

        _context.Images.Add(image);
        await _context.SaveChangesAsync();

        return Ok(new { key });
    }

    [HttpGet("{key}")]
    public async Task<IActionResult> GetImage(string key)
    {
        var image = await _context.Images.FirstOrDefaultAsync(i => i.Key == key);

        if (image == null)
        {
            return NotFound();
        }

        var stream = await _s3Service.GetObject(key);
        return File(stream, "image/jpeg");
    }

    [HttpGet]
    public async Task<IActionResult> GetImages()
    {
        var images = await _context.Images.ToListAsync();
        return Ok(images);
    }
}
