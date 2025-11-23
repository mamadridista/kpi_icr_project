
using kpi_icr_project.models;
using kpi_icr_project.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;


namespace KpiIcrApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class KpiIcrController : ControllerBase
{
    private readonly AppDbContext _context;

    public KpiIcrController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/kpiicr
    [HttpGet]
    [Authorize]
    public async Task<ActionResult<IEnumerable<KpiIcr>>> GetKpiIcrs()
    {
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
    [Authorize]
    public async Task<ActionResult<KpiIcr>> GetKpiIcr(int id)
    {
        var item = await _context.KpiIcrs.FindAsync(id);
        if (item == null) return NotFound();
        return Ok(item);
    }

    // GET: api/kpiicr/filter?site=TEH&region=North
    [HttpGet("filter")]
    [Authorize]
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
}
