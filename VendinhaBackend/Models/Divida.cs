using System.ComponentModel.DataAnnotations;

namespace VendinhaBackend.Models;

/// <summary>
/// Representa uma dívida (fiado) de um cliente.
/// </summary>
public class Divida
{
    public int Id { get; set; }

    /// <summary>Id do cliente que está devendo.</summary>
    public int ClienteId { get; set; }

    [Required(ErrorMessage = "A descrição é obrigatória.")]
    public string Descricao { get; set; } = string.Empty;

    [Range(0.01, 1000000, ErrorMessage = "O valor deve ser maior que zero.")]
    public decimal Valor { get; set; }

    /// <summary>Indica se a dívida já foi paga.</summary>
    public bool Pago { get; set; }
}