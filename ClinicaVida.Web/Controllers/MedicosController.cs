using ClinicaVida.Web.Data;
using ClinicaVida.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicaVida.Web.Controllers;

public class MedicosController : Controller
{
    private readonly ClinicaContext _context;

    public MedicosController(ClinicaContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int? especialidadeId)
    {
        var query = _context.Medicos
            .Include(m => m.Especialidade)
            .AsNoTracking();
        if (especialidadeId is not null)
        {
            query = query.Where(medico => medico.EspecialidadeId == especialidadeId);
        }

        ViewBag.Especialidades = await _context.Especialidades
            .AsNoTracking()
            .OrderBy(especialidade => especialidade.Nome)
            .ToListAsync();

        return View(await query.OrderBy(medico => medico.Nome).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var medico = await _context.Medicos
            .Include(m => m.Especialidade)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);

        if (medico is null) return NotFound();
        return View(medico);
    }

    [Authorize(Roles = "Recepcao")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();

        var medico = await _context.Medicos
            .Include(m => m.Especialidade)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);

        if (medico is null) return NotFound();
        return View(medico);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Recepcao")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var medico = await _context.Medicos.FindAsync(id);
        if (medico is null) return NotFound();

        _context.Medicos.Remove(medico);
        try
        {
            await _context.SaveChangesAsync();
            TempData["Sucesso"] = "Médico excluído.";
        }
        catch (DbUpdateException)
        {
            TempData["Erro"] = "Não é possível excluir um médico que já tem consultas.";
        }

        return RedirectToAction(nameof(Index));
    }
}
