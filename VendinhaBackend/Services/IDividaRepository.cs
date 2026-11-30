using VendinhaBackend.Models;

namespace VendinhaBackend.Services;

/// <summary>
/// O que o serviço precisa saber sobre as dívidas guardadas.
/// Repare: nada aqui fala de banco, SQL ou Entity Framework.
/// </summary>
public interface IDividaRepository
{
    Task<List<Divida>> ListarAsync();
    Task<Divida?> ObterAsync(int id);

    void Adicionar(Divida divida);
    void Remover(Divida divida);

    // Grava de uma vez tudo o que foi adicionado, alterado ou removido
    Task SalvarAsync();
}