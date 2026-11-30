using Microsoft.AspNetCore.Mvc;
using VendinhaBackend.Models;
using VendinhaBackend.Services;

namespace VendinhaBackend.Controllers;

/// <summary>
/// O "garçom": recebe a requisição, chama o serviço e escolhe a resposta HTTP.
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class ClientesController : ControllerBase
{
    private readonly IClienteService _servico;

    public ClientesController(IClienteService servico)
    {
        _servico = servico;
    }

    // GET: api/Clientes
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Cliente>>> GetClientes()
    {
        return Ok(await _servico.ListarAsync());
    }

    // GET: api/Clientes/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Cliente>> GetCliente(int id)
    {
        var cliente = await _servico.ObterAsync(id);

        if (cliente is null)
        {
            return NotFound(); // null -> 404
        }

        return Ok(cliente);
    }

    // POST: api/Clientes
    [HttpPost]
    public async Task<ActionResult<Cliente>> PostCliente(Cliente cliente)
    {
        try
        {
            var criado = await _servico.CriarAsync(cliente);
            return CreatedAtAction(nameof(GetCliente), new { id = criado.Id }, criado);
        }
        catch (RegraDeNegocioException ex)
        {
            return BadRequest(ex.Message); // regra quebrada -> 400
        }
    }

    // PUT: api/Clientes/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutCliente(int id, Cliente clienteAtualizado)
    {
        try
        {
            var atualizado = await _servico.AtualizarAsync(id, clienteAtualizado);

            if (!atualizado)
            {
                return NotFound(); // false -> 404
            }

            return NoContent();
        }
        catch (RegraDeNegocioException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // DELETE: api/Clientes/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCliente(int id)
    {
        var removido = await _servico.RemoverAsync(id);

        if (!removido)
        {
            return NotFound();
        }

        return NoContent();
    }
}
