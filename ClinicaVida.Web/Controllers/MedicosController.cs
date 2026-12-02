using Microsoft.AspNetCore.Mvc;
using ClinicaVida.Web.Models;

namespace ClinicaVida.Web.Controllers;

public class MedicosController : Controller
{
    public IActionResult Index(int? especialidadeId)
    {
        var medicos = ClinicaEmMemoria.Medicos.AsEnumerable();

        if (especialidadeId is not null)
        {
            medicos = medicos.Where(medico => medico.EspecialidadeId == especialidadeId);
        }

        ViewBag.Especialidades = ClinicaEmMemoria.Especialidades;

        return View(medicos.OrderBy(medico => medico.Nome).ToList());
    }

    public IActionResult Details(int id)
    {
        var medico = ClinicaEmMemoria.Medicos.FirstOrDefault(item => item.Id == id);
        if (medico is null) return NotFound();

        medico.Especialidade = ClinicaEmMemoria.Especialidades
            .FirstOrDefault(especialidade => especialidade.Id == medico.EspecialidadeId);

        return View(medico);
    }
}
