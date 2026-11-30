using Microsoft.AspNetCore.Mvc;
using VendinhaBackend.Models;
using VendinhaBackend.Services;

namespace VendinhaBackend.Controllers;

/// <summary>
/// O "garçom" das dívidas: recebe a requisição, chama o serviço e escolhe a resposta HTTP.
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class DividasController : ControllerBase
{
    private readonly IDividaService _servico;

    public DividasController(IDividaService servico)
    {
        _servico = servico;
    }

    // GET: api/Dividas
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Divida>>> GetDividas()
    {
        return Ok(await _servico.ListarAsync());
    }

    // GET: api/Dividas/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Divida>> GetDivida(int id)
    {
        var divida = await _servico.ObterAsync(id);

        if (divida is null)
        {
            return NotFound(); // null -> 404
        }

        return Ok(divida);
    }

    // POST: api/Dividas
    [HttpPost]
    public async Task<ActionResult<Divida>> PostDivida(Divida divida)
    {
        var criada = await _servico.CriarAsync(divida);
        return CreatedAtAction(nameof(GetDivida), new { id = criada.Id }, criada);
    }

    // PUT: api/Dividas/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutDivida(int id, Divida dividaAtualizada)
    {
        try
        {
            var atualizada = await _servico.AtualizarAsync(id, dividaAtualizada);

            if (!atualizada)
            {
                return NotFound(); // false -> 404
            }

            return NoContent();
        }
        catch (RegraDeNegocioException ex)
        {
            return BadRequest(ex.Message); // regra quebrada -> 400
        }
    }

    // DELETE: api/Dividas/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteDivida(int id)
    {
        var removida = await _servico.RemoverAsync(id);

        if (!removida)
        {
            return NotFound();
        }

        return NoContent();
    }
}