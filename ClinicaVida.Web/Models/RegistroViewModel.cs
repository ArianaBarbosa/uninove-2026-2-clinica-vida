using System.ComponentModel.DataAnnotations;

namespace ClinicaVida.Web.Models;

public class RegistroViewModel
{
    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a senha.")]
    [StringLength(100, MinimumLength = 8,
        ErrorMessage = "A senha precisa de pelo menos 8 caracteres.")]
    [DataType(DataType.Password)]
    public string Senha { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Display(Name = "Confirmação da senha")]
    [Compare(nameof(Senha), ErrorMessage = "As senhas não conferem.")]
    public string Confirmacao { get; set; } = string.Empty;
}
