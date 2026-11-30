using Microsoft.EntityFrameworkCore;
using VendinhaBackend.Data;
using VendinhaBackend.Services;

var builder = WebApplication.CreateBuilder(args);

// Registra os controllers (as classes que recebem as requisições HTTP)
builder.Services.AddControllers();

// Registra o AppDbContext e diz que o banco é SQLite,
// usando a connection string do appsettings.json
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Contexto 1: Clientes
// Quando alguém pedir IClienteRepository, entregue a implementação com EF
builder.Services.AddScoped<IClienteRepository, ClienteRepositoryEf>();
// Quando alguém pedir IClienteService, entregue um ClienteService
builder.Services.AddScoped<IClienteService, ClienteService>();

// Contexto 2: Dívidas
builder.Services.AddScoped<IDividaRepository, DividaRepositoryEf>();
builder.Services.AddScoped<IDividaService, DividaService>();

// Swagger: gera a documentação da API e uma página para testar os endpoints
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Em desenvolvimento, habilita a página do Swagger em /swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();
