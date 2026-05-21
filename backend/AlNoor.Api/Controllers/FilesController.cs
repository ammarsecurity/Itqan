using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AlNoor.Api.Controllers;

/// <summary>رفع الملفات (وصولات الدفع، صور الأساتذة، الملازم، الفيديوهات...)</summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FilesController : ControllerBase
{
    private readonly IWebHostEnvironment _env;
    private static readonly string[] Allowed =
        { ".jpg", ".jpeg", ".png", ".webp", ".gif", ".pdf", ".mp4", ".webm", ".doc", ".docx" };

    public FilesController(IWebHostEnvironment env) => _env = env;

    [HttpPost("upload")]
    [RequestSizeLimit(200_000_000)] // 200MB
    public async Task<IActionResult> Upload(IFormFile file, [FromQuery] string folder = "general")
    {
        if (file is null || file.Length == 0)
            return BadRequest(new { message = "لم يتم اختيار ملف" });

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!Allowed.Contains(ext))
            return BadRequest(new { message = "نوع الملف غير مسموح" });

        var safeFolder = string.Concat(folder.Where(char.IsLetterOrDigit));
        if (string.IsNullOrEmpty(safeFolder)) safeFolder = "general";

        var root = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        var dir = Path.Combine(root, "uploads", safeFolder);
        Directory.CreateDirectory(dir);

        var name = $"{Guid.NewGuid():N}{ext}";
        var full = Path.Combine(dir, name);
        await using (var stream = System.IO.File.Create(full))
            await file.CopyToAsync(stream);

        var url = $"/uploads/{safeFolder}/{name}";
        return Ok(new { url });
    }
}
