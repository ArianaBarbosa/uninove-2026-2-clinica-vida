using ClinicaVida.Web.Data;
using ClinicaVida.Web.Models;
using ClinicaVida.Web.Models.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicaVida.Web.Controllers;

[ApiController]
[Route("api/consultas")]
[Authorize]
public class ConsultasApiController : ControllerBase
{
    private readonly ClinicaContext _context;

    public ConsultasApiController(ClinicaContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ConsultaResponse>>> GetConsultas(
        [FromQuery] DateTime? data,
        [FromQuery] int? medicoId)
    {
        var query = _context.Consultas.AsQueryable();

        if (data is not null) query = query.Where(c => c.Data == data.Value.Date);
        if (medicoId is not null) query = query.Where(c => c.MedicoId == medicoId);

        var consultas = await query
            .OrderBy(c => c.Data)
            .ThenBy(c => c.Horario)
            .ToListAsync();

        return Ok(consultas.Select(ParaResposta));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ConsultaResponse>> GetConsulta(int id)
    {
        var consulta = await _context.Consultas.FindAsync(id);
        if (consulta is null) return NotFound();

        return Ok(ParaResposta(consulta));
    }

    [HttpPost]
    public async Task<ActionResult<ConsultaResponse>> PostConsulta(ConsultaRequest dto)
    {
        if (!TimeSpan.TryParse(dto.Horario, out var horario))
            return BadRequest("Horário inválido. Use o formato HH:mm.");

        if (!await _context.Pacientes.AnyAsync(p => p.Id == dto.PacienteId))
            return BadRequest("Paciente inexistente.");

        if (!await _context.Medicos.AnyAsync(m => m.Id == dto.MedicoId))
            return BadRequest("Médico inexistente.");

        var consulta = new Consulta
        {
            PacienteId = dto.PacienteId,
            MedicoId = dto.MedicoId,
            Data = dto.Data.Date,
            Horario = horario,
            Observacoes = dto.Observacoes
        };

        _context.Consultas.Add(consulta);
        await _context.SaveChangesAsync();

        var resposta = ParaResposta(consulta);
        return CreatedAtAction(nameof(GetConsulta), new { id = consulta.Id }, resposta);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> PutConsulta(int id, ConsultaRequest dto)
    {
        var consulta = await _context.Consultas.FindAsync(id);
        if (consulta is null) return NotFound();

        if (!TimeSpan.TryParse(dto.Horario, out var horario))
            return BadRequest("Horário inválido. Use o formato HH:mm.");

        consulta.PacienteId = dto.PacienteId;
        consulta.MedicoId = dto.MedicoId;
        consulta.Data = dto.Data.Date;
        consulta.Horario = horario;
        consulta.Observacoes = dto.Observacoes;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteConsulta(int id)
    {
        var consulta = await _context.Consultas.FindAsync(id);
        if (consulta is null) return NotFound();

        _context.Consultas.Remove(consulta);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    private static ConsultaResponse ParaResposta(Consulta consulta) => new(
        consulta.Id,
        consulta.PacienteId,
        consulta.MedicoId,
        consulta.Data.ToString("yyyy-MM-dd"),
        consulta.Horario.ToString(@"hh\:mm"),
        consulta.Observacoes);
}
