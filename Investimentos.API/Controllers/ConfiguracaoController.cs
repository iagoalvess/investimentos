using Investimentos.API.Data;
using Investimentos.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Investimentos.API.Controllers;

/// <summary>
/// Controlador para gerenciar configurações.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ConfiguracaoController : ControllerBase
{
    private readonly AppDbContext _context;

    /// <summary>
    /// Inicializa uma nova instância do controlador de configuração.
    /// </summary>
    /// <param name="context">O contexto de banco de dados.</param>
    public ConfiguracaoController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Obtém a configuração atual.
    /// </summary>
    /// <returns>A configuração ou um fallback se não encontrada.</returns>
    [HttpGet]
    public async Task<ActionResult<Configuracao>> GetConfiguracao()
    {
        var config = await _context.Configuracoes.FindAsync(1);

        if (config == null)
        {
            return new Configuracao
            {
                Id = 1,
                TaxaCdiAtual = 10.75m,
                TaxaIpcaAtual = 4.5m
            };
        }

        return config;
    }

    /// <summary>
    /// Atualiza a configuração.
    /// </summary>
    /// <param name="input">Os dados de entrada para atualização.</param>
    /// <returns>A configuração atualizada.</returns>
    [HttpPut]
    public async Task<IActionResult> UpdateConfiguracao([FromBody] ConfiguracaoInputModel input)
    {
        var config = await _context.Configuracoes.FindAsync(1);

        if (config == null) return NotFound("Configuração não encontrada no banco.");

        config.TaxaCdiAtual = input.TaxaCdiAtual;
        config.TaxaIpcaAtual = input.TaxaIpcaAtual;

        config.UltimaAtualizacao = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(config);
    }
}

/// <summary>
/// Modelo de entrada para atualização de configuração.
/// </summary>
public class ConfiguracaoInputModel
{
    /// <summary>
    /// Obtém ou define a taxa CDI atual.
    /// </summary>
    public decimal TaxaCdiAtual { get; set; }

    /// <summary>
    /// Obtém ou define a taxa IPCA atual.
    /// </summary>
    public decimal TaxaIpcaAtual { get; set; }
}