using Investimentos.API.Data;
using Investimentos.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Investimentos.API.Controllers;

/// <summary>
/// Controlador para o dashboard de investimentos.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ICalculadoraInvestimento _calculadora;

    /// <summary>
    /// Inicializa uma nova instância do controlador de dashboard.
    /// </summary>
    /// <param name="context">O contexto de banco de dados.</param>
    /// <param name="calculadora">O serviço de cálculo de investimentos.</param>
    public DashboardController(AppDbContext context, ICalculadoraInvestimento calculadora)
    {
        _context = context;
        _calculadora = calculadora;
    }

    /// <summary>
    /// Obtém os dados do dashboard, incluindo resumo, gráficos e lista de ativos.
    /// </summary>
    /// <returns>Os dados do dashboard.</returns>
    [HttpGet]
    public async Task<IActionResult> GetDashboard()
    {
        var investimentos = await _context.Investimentos.ToListAsync();
        var config = await _context.Configuracoes.FirstOrDefaultAsync()
                     ?? new Models.Configuracao { TaxaCdiAtual = 10.75m, TaxaIpcaAtual = 4.5m };

        var carteiraCalculada = investimentos
            .Select(i => _calculadora.CalcularSituacaoAtual(i, config))
            .ToList();

        var totalInvestido = carteiraCalculada.Sum(c => c.Investimento.ValorAplicado);
        var saldoTotalLiquido = carteiraCalculada.Sum(c => c.SaldoLiquido);
        var lucroTotal = carteiraCalculada.Sum(c => c.Lucro);

        var rentabilidadePercentual = totalInvestido > 0
            ? (lucroTotal / totalInvestido) * 100
            : 0;

        var porBanco = carteiraCalculada
            .GroupBy(c => c.Investimento.Instituicao)
            .Select(g => new { Nome = g.Key, Valor = g.Sum(x => x.SaldoLiquido) })
            .ToList();

        var porTipo = carteiraCalculada
            .GroupBy(c => c.Investimento.Tipo)
            .Select(g => new { Nome = g.Key.ToString(), Valor = g.Sum(x => x.SaldoLiquido) })
            .ToList();

        var listaDetalhada = carteiraCalculada.OrderBy(c => c.Investimento.DataVencimento);

        return Ok(new
        {
            Resumo = new
            {
                TotalInvestido = totalInvestido,
                SaldoAtualEstimado = saldoTotalLiquido,
                RentabilidadeGeral = rentabilidadePercentual,
                LucroTotal = lucroTotal
            },
            Graficos = new
            {
                PorInstituicao = porBanco,
                PorTipoAtivo = porTipo
            },
            ListaAtivos = listaDetalhada
        });
    }
}