using ClinicaVida.Web.Data;
using ClinicaVida.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace ClinicaVida.Web.Controllers;

[Authorize(Roles = "Recepcao")]

public class PacientesController : Controller
{
    private readonly ClinicaContext _context;

    public PacientesController(ClinicaContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var pacientes = await _context.Pacientes
            .OrderBy(p => p.Nome)
            .ToListAsync();
        return View(pacientes);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var paciente = await _context.Pacientes
            .FirstOrDefaultAsync(p => p.Id == id);

        if (paciente == null) return NotFound();

        return View(paciente);
    }

    public async Task<IActionResult> Historico(int? id)
    {
        if (id == null) return NotFound();

        var paciente = await _context.Pacientes
            .Include(p => p.Consultas.OrderByDescending(c => c.Data))
                .ThenInclude(c => c.Medico)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);

        if (paciente == null) return NotFound();

        return View(paciente);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Paciente paciente)
    {
        if (!ModelState.IsValid) return View(paciente);

        _context.Add(paciente);
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = $"Paciente {paciente.Nome} cadastrado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var paciente = await _context.Pacientes.FindAsync(id);
        if (paciente == null) return NotFound();

        return View(paciente);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Paciente paciente)
    {
        if (id != paciente.Id) return NotFound();
        if (!ModelState.IsValid) return View(paciente);

        _context.Update(paciente);
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Cadastro atualizado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var paciente = await _context.Pacientes
            .FirstOrDefaultAsync(p => p.Id == id);

        if (paciente == null) return NotFound();

        return View(paciente);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var paciente = await _context.Pacientes.FindAsync(id);
        if (paciente == null) return NotFound();

        _context.Pacientes.Remove(paciente);
        try
        {
            await _context.SaveChangesAsync();
            TempData["Sucesso"] = "Paciente excluído.";
        }
        catch (DbUpdateException)
        {
            TempData["Erro"] = "Não é possível excluir um paciente que já tem consultas.";
        }

        return RedirectToAction(nameof(Index));
    }
}
