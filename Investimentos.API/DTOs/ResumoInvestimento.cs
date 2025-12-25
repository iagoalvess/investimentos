using Investimentos.API.Models;

namespace Investimentos.API.DTOs;

/// <summary>
/// DTO para retorno do resumo do investimento.
/// </summary>
public class ResumoInvestimento
{
    /// <summary>
    /// Obtém ou define o investimento.
    /// </summary>
    public Investimento Investimento { get; set; } = null!;

    /// <summary>
    /// Obtém ou define o saldo bruto.
    /// </summary>
    public decimal SaldoBruto { get; set; }

    /// <summary>
    /// Obtém ou define o lucro.
    /// </summary>
    public decimal Lucro { get; set; }

    /// <summary>
    /// Obtém ou define o valor do IOF.
    /// </summary>
    public decimal ValorIof { get; set; }

    /// <summary>
    /// Obtém ou define o imposto devido.
    /// </summary>
    public decimal ImpostoDevido { get; set; }

    /// <summary>
    /// Obtém ou define o saldo líquido.
    /// </summary>
    public decimal SaldoLiquido { get; set; }

    /// <summary>
    /// Obtém ou define os dias corridos.
    /// </summary>
    public int DiasCorridos { get; set; }

    /// <summary>
    /// Obtém ou define a alíquota de IR aplicada.
    /// </summary>
    public decimal AliquotaIrAplicada { get; set; }
}