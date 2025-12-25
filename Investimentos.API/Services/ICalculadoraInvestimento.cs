using Investimentos.API.DTOs;
using Investimentos.API.Models;

namespace Investimentos.API.Services;

/// <summary>
/// Interface para o serviço de cálculo de investimentos.
/// </summary>
public interface ICalculadoraInvestimento
{
    /// <summary>
    /// Calcula a situação atual do investimento com base na configuração.
    /// </summary>
    /// <param name="inv">O investimento a ser calculado.</param>
    /// <param name="config">A configuração atual.</param>
    /// <returns>Um resumo do investimento com cálculos realizados.</returns>
    ResumoInvestimento CalcularSituacaoAtual(Investimento inv, Configuracao config);
}