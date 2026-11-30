using Microsoft.EntityFrameworkCore;
using VendinhaBackend.Models;
using VendinhaBackend.Services;

namespace VendinhaBackend.Data;

/// <summary>
/// Implementação do contrato usando Entity Framework Core.
/// É o único lugar, fora do AppDbContext, que conhece o EF.
/// </summary>
public class ClienteRepositoryEf : IClienteRepository
{
    private readonly AppDbContext _context;

    public ClienteRepositoryEf(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Cliente>> ListarAsync()
    {
        return await _context.Clientes.ToListAsync();
    }

    public async Task<Cliente?> ObterAsync(int id)
    {
        return await _context.Clientes.FindAsync(id);
    }

    public async Task<bool> ExisteCpfAsync(string cpf, int? idIgnorado)
    {
        return await _context.Clientes.AnyAsync(c =>
            c.Cpf == cpf &&
            (idIgnorado == null || c.Id != idIgnorado));
    }

    public void Adicionar(Cliente cliente)
    {
        _context.Clientes.Add(cliente);
    }

    public void Remover(Cliente cliente)
    {
        _context.Clientes.Remove(cliente);
    }

    public async Task SalvarAsync()
    {
        await _context.SaveChangesAsync();
    }
}
