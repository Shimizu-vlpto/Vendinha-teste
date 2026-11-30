# VendinhaBackend

API REST em **ASP.NET Core (.NET 10)** com **Entity Framework Core + SQLite** para gerenciar clientes e dívidas de uma vendinha.
Organizada em 3 camadas (Controller → Service → Repository), com **2 contextos**: Clientes e Dívidas.

## Estrutura

```
VendinhaBackend/
├── Controllers/
│   ├── ClientesController.cs      # Contexto 1: endpoints de clientes
│   └── DividasController.cs       # Contexto 2: endpoints de dívidas
├── Models/
│   ├── Cliente.cs
│   └── Divida.cs
├── Services/                      # Regras de negócio + contratos (interfaces)
│   ├── IClienteService.cs / ClienteService.cs / IClienteRepository.cs
│   ├── IDividaService.cs  / DividaService.cs  / IDividaRepository.cs
│   └── RegraDeNegocioException.cs
├── Data/                          # Entity Framework
│   ├── AppDbContext.cs
│   ├── ClienteRepositoryEf.cs
│   └── DividaRepositoryEf.cs
├── VendinhaBackend.http           # Requisições prontas para testar
└── Program.cs                     # Injeção de dependência
```

## Endpoints

| Método | Endpoint | Respostas |
|--------|----------|-----------|
| GET | `/api/Clientes` | 200 |
| GET | `/api/Clientes/{id}` | 200, 404 |
| POST | `/api/Clientes` | 201, 400 |
| PUT | `/api/Clientes/{id}` | 204, 400, 404 |
| DELETE | `/api/Clientes/{id}` | 204, 404 |
| GET | `/api/Dividas` | 200 |
| GET | `/api/Dividas/cliente/{clienteId}` | 200 |
| GET | `/api/Dividas/{id}` | 200, 404 |
| POST | `/api/Dividas` | 201, 400 |
| PUT | `/api/Dividas/{id}` | 204, 400, 404 |
| DELETE | `/api/Dividas/{id}` | 204, 404 |

## Regras de negócio

**Clientes**
1. Não pode haver dois clientes com o mesmo CPF.
2. A data de nascimento não pode estar no futuro.

**Dívidas**
1. O cliente da dívida precisa existir.
2. A data de pagamento não pode estar no futuro.
3. Só pode ter data de pagamento se a dívida estiver paga.

## Como executar

```bash
cd VendinhaBackend
dotnet ef migrations add CriacaoInicial
dotnet ef database update
dotnet run
```

Depois acesse o Swagger em `http://localhost:5179/swagger`, ou use o arquivo `VendinhaBackend.http`.
