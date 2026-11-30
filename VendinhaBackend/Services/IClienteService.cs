using VendinhaBackend.Models;

namespace VendinhaBackend.Services;

/// <summary>
/// O "cardápio": o que o serviço de clientes sabe fazer.
/// </summary>
public interface IClienteService
{
    Task<List<Cliente>> ListarAsync();
    Task<Cliente?> ObterAsync(int id);
    Task<Cliente> CriarAsync(Cliente cliente);
    Task<bool> AtualizarAsync(int id, Cliente clienteAtualizado);
    Task<bool> RemoverAsync(int id);
}
