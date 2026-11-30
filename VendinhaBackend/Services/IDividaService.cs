using VendinhaBackend.Models;

namespace VendinhaBackend.Services;

/// <summary>
/// O "cardápio": o que o serviço de dívidas sabe fazer.
/// </summary>
public interface IDividaService
{
    Task<List<Divida>> ListarAsync();
    Task<Divida?> ObterAsync(int id);
    Task<Divida> CriarAsync(Divida divida);
    Task<bool> AtualizarAsync(int id, Divida dividaAtualizada);
    Task<bool> RemoverAsync(int id);
}