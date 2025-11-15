using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MicroserviceEmployer.Data;
using MicroserviceEmployer.Models;

namespace MicroserviceEmployer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployersController : ControllerBase
{
    private readonly EmployerDbContext _context;

    public EmployersController(EmployerDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Employer>>> GetEmployers()
    {
        return await _context.Employers.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Employer>> GetEmployer(long id)
    {
        var employer = await _context.Employers.FindAsync(id);

        if (employer == null)
        {
            return NotFound();
        }

        return employer;
    }

    [HttpPost]
    public async Task<ActionResult<Employer>> PostEmployer(Employer employer)
    {
        _context.Employers.Add(employer);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetEmployer), new { id = employer.Id }, employer);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutEmployer(long id, Employer employer)
    {
        if (id != employer.Id)
        {
            return BadRequest();
        }

        _context.Entry(employer).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!EmployerExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEmployer(long id)
    {
        var employer = await _context.Employers.FindAsync(id);
        if (employer == null)
        {
            return NotFound();
        }

        _context.Employers.Remove(employer);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool EmployerExists(long id)
    {
        return _context.Employers.Any(e => e.Id == id);
    }
}

