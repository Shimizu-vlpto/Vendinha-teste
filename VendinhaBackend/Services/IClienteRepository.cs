using VendinhaBackend.Models;

namespace VendinhaBackend.Services;

/// <summary>
/// O que o serviço precisa saber sobre os clientes guardados.
/// Fica junto do serviço: quem define o contrato é quem precisa dele.
/// Repare: nada aqui fala de banco, SQL ou Entity Framework.
/// </summary>
public interface IClienteRepository
{
    Task<List<Cliente>> ListarAsync();
    Task<Cliente?> ObterAsync(int id);

    // "Existe um cliente com este CPF?" (regra 1)
    Task<bool> ExisteCpfAsync(string cpf, int? idIgnorado);

    void Adicionar(Cliente cliente);
    void Remover(Cliente cliente);

    // Grava de uma vez tudo o que foi adicionado, alterado ou removido
    Task SalvarAsync();
}
