using ClinicaVida.Web.Data;
using ClinicaVida.Web.Models;
using ClinicaVida.Web.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace ClinicaVida.Web.Controllers;

[Authorize(Roles = "Recepcao")]

public class ConsultasController : Controller
{
    private const string ChaveEspecialidade = "AgendamentoEspecialidadeId";
    private const string ChaveMedico = "AgendamentoMedicoId";
    private const string CookieUnidade = "unidade-preferida";

    private static readonly string[] Unidades =
        { "Tatuapé", "Santana", "Vila Mariana" };

    private readonly ClinicaContext _context;

    public ConsultasController(ClinicaContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index(DateTime? data)
    {
        var dia = (data ?? DateTime.Today).Date;
        var agenda = await _context.Consultas
            .Include(c => c.Paciente)
            .Include(c => c.Medico)
                .ThenInclude(m => m!.Especialidade)
            .Where(c => c.Data == dia)
            .OrderBy(c => c.Horario)
            .AsNoTracking()
            .ToListAsync();

        ViewData["Data"] = dia;
        return View(agenda);
    }

    public async Task<IActionResult> Relatorio()
    {
        var relatorio = await _context.Consultas
            .GroupBy(c => c.Medico!.Especialidade!.Nome)
            .Select(g => new RelatorioItemViewModel
            {
                Especialidade = g.Key,
                Total = g.Count()
            })
            .OrderByDescending(item => item.Total)
            .ToListAsync();

        return View(relatorio);
    }

    [AllowAnonymous]
    public IActionResult Solicitar() => View();

    [HttpGet]
    public async Task<IActionResult> Agendar(int? especialidadeId)
    {
        var especialidades = await _context.Especialidades
            .OrderBy(e => e.Nome)
            .ToListAsync();

        ViewBag.Especialidades = new SelectList(especialidades, "Id", "Nome", especialidadeId);
        ViewBag.Unidades = new SelectList(Unidades, Request.Cookies[CookieUnidade]);

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Agendar(int especialidadeId, int medicoId, string unidade)
    {
        if (medicoId <= 0)
        {
            TempData["Aviso"] = "Selecione um médico para continuar.";
            return RedirectToAction(nameof(Agendar), new { especialidadeId });
        }

        HttpContext.Session.SetInt32(ChaveEspecialidade, especialidadeId);
        HttpContext.Session.SetInt32(ChaveMedico, medicoId);

        Response.Cookies.Append(CookieUnidade, unidade, new CookieOptions
        {
            Expires = DateTimeOffset.UtcNow.AddDays(30),
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Lax,
            IsEssential = true
        });

        return RedirectToAction(nameof(AgendarHorario));
    }

    [HttpGet]
    public async Task<IActionResult> AgendarHorario()
    {
        var medicoId = HttpContext.Session.GetInt32(ChaveMedico);

        if (medicoId is null)
        {
            TempData["Aviso"] = "Comece pela escolha do médico.";
            return RedirectToAction(nameof(Agendar));
        }

        ViewBag.MedicoId = medicoId.Value;
        await CarregarEtapa2(medicoId.Value);

        return View(new Consulta { Data = DateTime.Today });
    }

    private async Task CarregarEtapa2(int medicoId)
    {
        var medico = await _context.Medicos.FindAsync(medicoId);

        ViewBag.MedicoNome = medico?.Nome ?? "médico não encontrado";
        ViewBag.Pacientes = new SelectList(
            await _context.Pacientes.OrderBy(p => p.Nome).ToListAsync(), "Id", "Nome");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AgendarHorario(Consulta consulta)
    {
        var medicoId = HttpContext.Session.GetInt32(ChaveMedico);

        if (medicoId is null)
        {
            TempData["Aviso"] = "Sua sessão expirou. Comece de novo.";
            return RedirectToAction(nameof(Agendar));
        }

        consulta.MedicoId = medicoId.Value;
        ModelState.Remove(nameof(Consulta.MedicoId));

        if (consulta.Data.Date < DateTime.Today)
        {
            ModelState.AddModelError(nameof(Consulta.Data), "A consulta precisa ser em uma data futura.");
        }

        if (consulta.Horario < new TimeSpan(7, 0, 0) || consulta.Horario >= new TimeSpan(19, 0, 0))
        {
            ModelState.AddModelError(nameof(Consulta.Horario), "A Clínica Vida+ atende das 07h às 19h.");
        }

        if (!ModelState.IsValid)
        {
            await CarregarEtapa2(medicoId.Value);
            return View(consulta);
        }

        _context.Consultas.Add(consulta);
        await _context.SaveChangesAsync();

        HttpContext.Session.Remove(ChaveEspecialidade);
        HttpContext.Session.Remove(ChaveMedico);

        TempData["Sucesso"] = "Consulta agendada com sucesso.";
        return RedirectToAction(nameof(Confirmacao), new { id = consulta.Id });
    }

    public async Task<JsonResult> MedicosPorEspecialidade(int especialidadeId)
    {
        var medicos = await _context.Medicos
            .Where(m => m.EspecialidadeId == especialidadeId)
            .OrderBy(m => m.Nome)
            .Select(m => new { id = m.Id, nome = m.Nome, crm = m.Crm })
            .ToListAsync();

        return Json(medicos);
    }

    public async Task<JsonResult> HorariosDisponiveis(int medicoId, DateTime data)
    {
        var ocupados = await _context.Consultas
            .Where(c => c.MedicoId == medicoId && c.Data == data.Date)
            .Select(c => c.Horario)
            .ToListAsync();

        var livres = new List<string>();
        var inicio = new TimeSpan(7, 0, 0);
        var fim = new TimeSpan(19, 0, 0);

        for (var horario = inicio; horario < fim; horario += TimeSpan.FromMinutes(30))
        {
            if (!ocupados.Contains(horario))
            {
                livres.Add(horario.ToString(@"hh\:mm"));
            }
        }

        return Json(livres);
    }

    public async Task<IActionResult> Confirmacao(int id)
    {
        var consulta = await _context.Consultas.FirstOrDefaultAsync(c => c.Id == id);

        if (consulta == null) return NotFound();

        ViewBag.MedicoNome = (await _context.Medicos.FindAsync(consulta.MedicoId))?.Nome;
        ViewBag.PacienteNome = (await _context.Pacientes.FindAsync(consulta.PacienteId))?.Nome;

        return View(consulta);
    }
}
