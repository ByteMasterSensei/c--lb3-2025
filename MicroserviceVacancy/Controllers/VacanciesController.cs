using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MicroserviceVacancy.Data;
using MicroserviceVacancy.Models;

namespace MicroserviceVacancy.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VacanciesController : ControllerBase
{
    private readonly VacancyDbContext _context;

    public VacanciesController(VacancyDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Vacancy>>> GetVacancies()
    {
        return await _context.Vacancies.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Vacancy>> GetVacancy(long id)
    {
        var vacancy = await _context.Vacancies.FindAsync(id);

        if (vacancy == null)
        {
            return NotFound();
        }

        return vacancy;
    }

    [HttpPost]
    public async Task<ActionResult<Vacancy>> PostVacancy(Vacancy vacancy)
    {
        _context.Vacancies.Add(vacancy);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetVacancy), new { id = vacancy.Id }, vacancy);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutVacancy(long id, Vacancy vacancy)
    {
        if (id != vacancy.Id)
        {
            return BadRequest();
        }

        _context.Entry(vacancy).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!VacancyExists(id))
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
    public async Task<IActionResult> DeleteVacancy(long id)
    {
        var vacancy = await _context.Vacancies.FindAsync(id);
        if (vacancy == null)
        {
            return NotFound();
        }

        _context.Vacancies.Remove(vacancy);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool VacancyExists(long id)
    {
        return _context.Vacancies.Any(e => e.Id == id);
    }
}

