using System.ComponentModel.DataAnnotations;

namespace ClinicaVida.Web.Models.Dtos;

public record ConsultaResponse(
    int Id,
    int PacienteId,
    int MedicoId,
    string Data,
    string Horario,
    string? Observacoes);

public class ConsultaRequest
{
    [Required(ErrorMessage = "Informe o paciente.")]
    [Range(1, int.MaxValue, ErrorMessage = "Informe o paciente.")]
    public int PacienteId { get; set; }

    [Required(ErrorMessage = "Informe o médico.")]
    [Range(1, int.MaxValue, ErrorMessage = "Informe o médico.")]
    public int MedicoId { get; set; }

    [Required(ErrorMessage = "Informe a data.")]
    public DateTime Data { get; set; }

    [Required(ErrorMessage = "Informe o horário.")]
    [RegularExpression(@"^\d{2}:\d{2}$", ErrorMessage = "Use o formato HH:mm.")]
    public string Horario { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Observacoes { get; set; }
}
