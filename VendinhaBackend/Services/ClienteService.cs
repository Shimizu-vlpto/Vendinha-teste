using VendinhaBackend.Models;

namespace VendinhaBackend.Services;

/// <summary>
/// O "cozinheiro": conhece as regras do negócio.
/// Não sabe nada de HTTP nem de Entity Framework.
/// </summary>
public class ClienteService : IClienteService
{
    private readonly IClienteRepository _repositorio;

    public ClienteService(IClienteRepository repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<List<Cliente>> ListarAsync()
    {
        return await _repositorio.ListarAsync();
    }

    // Devolve null quando o cliente não existe
    public async Task<Cliente?> ObterAsync(int id)
    {
        return await _repositorio.ObterAsync(id);
    }

    public async Task<Cliente> CriarAsync(Cliente cliente)
    {
        await ValidarRegrasAsync(cliente, idIgnorado: null);

        cliente.Id = 0;
        _repositorio.Adicionar(cliente);
        await _repositorio.SalvarAsync();

        return cliente;
    }

    // Devolve false quando o cliente não existe
    public async Task<bool> AtualizarAsync(int id, Cliente clienteAtualizado)
    {
        var cliente = await _repositorio.ObterAsync(id);

        if (cliente is null)
        {
            return false;
        }

        await ValidarRegrasAsync(clienteAtualizado, idIgnorado: id);

        cliente.NomeCompleto = clienteAtualizado.NomeCompleto;
        cliente.Cpf = clienteAtualizado.Cpf;
        cliente.Email = clienteAtualizado.Email;
        cliente.DataNascimento = clienteAtualizado.DataNascimento;

        await _repositorio.SalvarAsync();

        return true;
    }

    // Devolve false quando o cliente não existe
    public async Task<bool> RemoverAsync(int id)
    {
        var cliente = await _repositorio.ObterAsync(id);

        if (cliente is null)
        {
            return false;
        }

        _repositorio.Remover(cliente);
        await _repositorio.SalvarAsync();

        return true;
    }

    // As regras de negócio moram aqui, num lugar só.
    // idIgnorado: no PUT, o próprio cliente não conta como duplicado.
    private async Task ValidarRegrasAsync(Cliente cliente, int? idIgnorado)
    {
        // Regra 1: o serviço pergunta; o repositório só responde
        if (await _repositorio.ExisteCpfAsync(cliente.Cpf, idIgnorado))
        {
            throw new RegraDeNegocioException("Já existe um cliente com esse CPF.");
        }

        // Regra 2: a data de nascimento não pode estar no futuro
        if (cliente.DataNascimento > DateTime.Now)
        {
            throw new RegraDeNegocioException("A data de nascimento não pode estar no futuro.");
        }
    }
}
