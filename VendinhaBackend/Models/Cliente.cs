using System.ComponentModel.DataAnnotations;

namespace VendinhaBackend.Models;

/// <summary>
/// Representa um cliente da vendinha.
/// </summary>
public class Cliente
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome é obrigatório.")]
    public string NomeCompleto { get; set; } = string.Empty;

    [Required(ErrorMessage = "O CPF é obrigatório.")]
    public string Cpf { get; set; } = string.Empty;

    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    public string Email { get; set; } = string.Empty;

    public DateTime DataNascimento { get; set; }
}
