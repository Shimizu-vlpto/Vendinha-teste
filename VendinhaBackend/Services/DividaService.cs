using VendinhaBackend.Models;

namespace VendinhaBackend.Services;

/// <summary>
/// O "cozinheiro" das dívidas: conhece as regras do negócio.
/// Não sabe nada de HTTP nem de Entity Framework.
/// </summary>
public class DividaService : IDividaService
{
    private readonly IDividaRepository _repositorio;

    public DividaService(IDividaRepository repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<List<Divida>> ListarAsync()
    {
        return await _repositorio.ListarAsync();
    }

    // Devolve null quando a dívida não existe
    public async Task<Divida?> ObterAsync(int id)
    {
        return await _repositorio.ObterAsync(id);
    }

    public async Task<Divida> CriarAsync(Divida divida)
    {
        divida.Id = 0;
        _repositorio.Adicionar(divida);
        await _repositorio.SalvarAsync();

        return divida;
    }

    // Devolve false quando a dívida não existe
    public async Task<bool> AtualizarAsync(int id, Divida dividaAtualizada)
    {
        var divida = await _repositorio.ObterAsync(id);

        if (divida is null)
        {
            return false;
        }

        // Regra 1: uma dívida já paga não pode mais ser alterada
        if (divida.Pago)
        {
            throw new RegraDeNegocioException("Uma dívida já paga não pode ser alterada.");
        }

        divida.ClienteId = dividaAtualizada.ClienteId;
        divida.Descricao = dividaAtualizada.Descricao;
        divida.Valor = dividaAtualizada.Valor;
        divida.Pago = dividaAtualizada.Pago;

        await _repositorio.SalvarAsync();

        return true;
    }

    // Devolve false quando a dívida não existe
    public async Task<bool> RemoverAsync(int id)
    {
        var divida = await _repositorio.ObterAsync(id);

        if (divida is null)
        {
            return false;
        }

        _repositorio.Remover(divida);
        await _repositorio.SalvarAsync();

        return true;
    }
}