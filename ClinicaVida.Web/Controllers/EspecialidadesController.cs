using Microsoft.AspNetCore.Mvc;
using ClinicaVida.Web.Models;

namespace ClinicaVida.Web.Controllers;

public class EspecialidadesController : Controller
{
    public IActionResult Index()
    {
        var contagem = new Dictionary<int, int>();

        foreach (var especialidade in ClinicaEmMemoria.Especialidades)
        {
            contagem[especialidade.Id] = ClinicaEmMemoria.Medicos
                .Count(medico => medico.EspecialidadeId == especialidade.Id);
        }

        ViewBag.MedicosPorEspecialidade = contagem;

        return View(ClinicaEmMemoria.Especialidades);
    }

    public IActionResult Details(int id, string nome)
    {
        if (id < 1 || id > 3)
        {
            return NotFound();
        }

        ViewData["Id"] = id;
        ViewData["Nome"] = nome;

        return View();
    }
}
