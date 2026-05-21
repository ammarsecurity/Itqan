using AlNoor.Api.Data;
using AlNoor.Api.Dtos;
using AlNoor.Api.Models;
using AlNoor.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlNoor.Api.Controllers;

/// <summary>محتوى عام: الأساتذة، الملازم، الباقات، المراحل</summary>
[ApiController]
[Route("api")]
public class ContentController : ControllerBase
{
    private readonly AppDbContext _db;
    public ContentController(AppDbContext db) => _db = db;

    [HttpGet("teachers")]
    public async Task<IEnumerable<TeacherDto>> Teachers() =>
        (await _db.Teachers.OrderBy(t => t.Id).ToListAsync()).Select(t => t.ToDto());

    [HttpGet("teachers/{id:int}")]
    public async Task<ActionResult<TeacherDto>> Teacher(int id)
    {
        var t = await _db.Teachers.FindAsync(id);
        return t is null ? NotFound() : Ok(t.ToDto());
    }

    [HttpGet("booklets")]
    public async Task<IEnumerable<BookletDto>> Booklets([FromQuery] Grade? grade)
    {
        var q = _db.Booklets.AsQueryable();
        if (grade is not null) q = q.Where(b => b.Grade == grade);
        return (await q.OrderByDescending(b => b.Id).ToListAsync()).Select(b => b.ToDto());
    }

    [HttpGet("packages")]
    public async Task<IEnumerable<PackageDto>> Packages([FromQuery] Grade? grade)
    {
        var q = _db.Packages.Include(p => p.Items).Where(p => p.IsActive);
        if (grade is not null) q = q.Where(p => p.Grade == grade);
        return (await q.OrderBy(p => p.Grade).ToListAsync()).Select(p => p.ToDto());
    }

    [HttpGet("packages/{id:int}")]
    public async Task<ActionResult<PackageDto>> Package(int id)
    {
        var p = await _db.Packages.Include(x => x.Items).FirstOrDefaultAsync(x => x.Id == id);
        return p is null ? NotFound() : Ok(p.ToDto());
    }

    /// <summary>قائمة المراحل الدراسية</summary>
    [HttpGet("grades")]
    public IEnumerable<GradeRefDto> Grades() =>
        Enum.GetValues<Grade>().Select(g => new GradeRefDto((int)g, GradeNames.Arabic(g)));
}
