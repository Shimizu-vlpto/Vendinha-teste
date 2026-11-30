using Microsoft.EntityFrameworkCore;
using VendinhaBackend.Models;
using VendinhaBackend.Services;

namespace VendinhaBackend.Data;

/// <summary>
/// Implementação do contrato usando Entity Framework Core.
/// É o único lugar, fora do AppDbContext, que conhece o EF.
/// </summary>
public class DividaRepositoryEf : IDividaRepository
{
    private readonly AppDbContext _context;

    public DividaRepositoryEf(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Divida>> ListarAsync()
    {
        return await _context.Dividas.ToListAsync();
    }

    public async Task<Divida?> ObterAsync(int id)
    {
        return await _context.Dividas.FindAsync(id);
    }

    public void Adicionar(Divida divida)
    {
        _context.Dividas.Add(divida);
    }

    public void Remover(Divida divida)
    {
        _context.Dividas.Remove(divida);
    }

    public async Task SalvarAsync()
    {
        await _context.SaveChangesAsync();
    }
}