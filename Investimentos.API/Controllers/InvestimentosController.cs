using Investimentos.API.Data;
using Investimentos.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Investimentos.API.Controllers;

/// <summary>
/// Controlador para gerenciar investimentos.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class InvestimentosController : ControllerBase
{
    private readonly AppDbContext _context;

    /// <summary>
    /// Inicializa uma nova instância do controlador de investimentos.
    /// </summary>
    /// <param name="context">O contexto de banco de dados.</param>
    public InvestimentosController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Obtém a lista de todos os investimentos ordenados por data de aplicação decrescente.
    /// </summary>
    /// <returns>Uma lista de investimentos.</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Investimento>>> GetInvestimentos()
    {
        return await _context.Investimentos.OrderByDescending(i => i.DataAplicacao).ToListAsync();
    }

    /// <summary>
    /// Obtém um investimento pelo ID.
    /// </summary>
    /// <param name="id">O ID do investimento.</param>
    /// <returns>O investimento encontrado ou NotFound se não existir.</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<Investimento>> GetInvestimento(int id)
    {
        var investimento = await _context.Investimentos.FindAsync(id);
        if (investimento == null) return NotFound();
        return investimento;
    }

    /// <summary>
    /// Cria um novo investimento.
    /// </summary>
    /// <param name="investimento">O investimento a ser criado.</param>
    /// <returns>O investimento criado.</returns>
    [HttpPost]
    public async Task<ActionResult<Investimento>> PostInvestimento(Investimento investimento)
    {
        if (investimento.Tipo == TipoAtivo.LCI || investimento.Tipo == TipoAtivo.LCA)
        {
            investimento.IsentoIr = true;
        }

        _context.Investimentos.Add(investimento);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetInvestimento), new { id = investimento.Id }, investimento);
    }

    /// <summary>
    /// Atualiza um investimento existente.
    /// </summary>
    /// <param name="id">O ID do investimento.</param>
    /// <param name="investimento">Os dados atualizados do investimento.</param>
    /// <returns>NoContent se bem-sucedido.</returns>
    [HttpPut("{id}")]
    public async Task<IActionResult> PutInvestimento(int id, Investimento investimento)
    {
        if (id != investimento.Id) return BadRequest();

        _context.Entry(investimento).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Exclui um investimento pelo ID.
    /// </summary>
    /// <param name="id">O ID do investimento.</param>
    /// <returns>NoContent se excluído.</returns>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteInvestimento(int id)
    {
        var investimento = await _context.Investimentos.FindAsync(id);
        if (investimento == null) return NotFound();

        _context.Investimentos.Remove(investimento);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}