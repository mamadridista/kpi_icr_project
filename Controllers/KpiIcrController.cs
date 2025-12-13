
using kpi_icr_project.Enums;
using kpi_icr_project.Interfaces;
using kpi_icr_project.Models;
using kpi_icr_project.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.RegularExpressions;


namespace KpiIcrApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class KpiIcrController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly AccessService _access;

    public KpiIcrController(AppDbContext context, AccessService access)
    {
        _context = context;
        _access = access;
    }

    // GET: api/kpiicr
    [HttpGet]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult<IEnumerable<KpiIcr>>> GetKpiIcrs()
    {
        await _access.EnsureRoleAsync(UserRole.Admin);

        var query = _context.KpiIcrs.AsQueryable();

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(k => k.CrDay)
            .ToListAsync();

        return Ok(new
        {
            Total = total,
            Data = items
        });
    }

    // GET: api/kpiicr/5
    [HttpGet("{id}")]
    public async Task<ActionResult<KpiIcr>> GetKpiIcr(int id)
    {
        try
        {
            await _access.EnsureRoleAsync(UserRole.Admin, UserRole.Manager);

            var item = await _context.KpiIcrs.FindAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }
        catch (UnauthorizedAccessException e)
        {
            return Forbid();
        }

    }

    // GET: api/kpiicr/filter?site=TEH&region=North
    [HttpGet("filter")]
    [Authorize(Policy = "UserOrAbove")]
    public async Task<ActionResult<IEnumerable<KpiIcr>>> Filter(
        [FromQuery] string? site = null,
        [FromQuery] string? region = null,
        [FromQuery] DateOnly? Date = null)
    {
        var query = _context.KpiIcrs.AsQueryable();

        if (!Date.HasValue)
        {
            var lastDate = await query
            .OrderByDescending(k => k.Date)
            .Select(k => k.Date)
            .FirstOrDefaultAsync();

            Date = lastDate;
        }
          

        if (!string.IsNullOrEmpty(site))
            query = query.Where(k => k.Site == site);

        if (!string.IsNullOrEmpty(region))
            query = query.Where(k => k.Region == region);

        if (Date.HasValue)
        {
            //var dateUtc = DateTime.SpecifyKind(Date.Value, DateTimeKind.Utc);
            query = query.Where(k => k.Date == Date.Value);
        }
  
        try
        {
            var items = await query
            .OrderByDescending(k => k.CrDay)
            .Take(100)
            .ToListAsync();

            return Ok(items);
        }
        catch(Exception e)
        {
            return BadRequest("error");
        }
    }

    [HttpGet("by-element")]
    public async Task<IActionResult> GetSiteByElement([FromQuery] string element)
    {
        try
        {
            var query = _context.KpiIcrs.AsQueryable();
            if (string.IsNullOrWhiteSpace(element))
            return BadRequest("Element is required.");

            var el = query.FirstOrDefaultAsync(k => k.Element == element);
            if (el == null)
            {
                return NotFound("Element not found");
            }

            var site = Regex.Match(element, @"^[A-Z][0-9]{4}").Value;

            if (string.IsNullOrEmpty(site))
                return NotFound("Site not found for given element.");

            return Ok(site);
        }
        catch (Exception)
        {

            throw;
        }
    }
}
