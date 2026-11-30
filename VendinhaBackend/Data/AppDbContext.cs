using Microsoft.EntityFrameworkCore;
using VendinhaBackend.Models;

namespace VendinhaBackend.Data;

/// <summary>
/// A "porta" da API para o banco de dados.
/// </summary>
public class AppDbContext : DbContext
{
    // As opções (qual banco usar e onde ele está) vêm do Program.cs
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Cada DbSet vira uma tabela no banco.
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Divida> Dividas => Set<Divida>();
}
