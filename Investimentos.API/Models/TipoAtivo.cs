namespace Investimentos.API.Models;

/// <summary>
/// Enumera os tipos de ativos de investimento.
/// </summary>
public enum TipoAtivo
{
    /// <summary>
    /// Certificado de Depósito Bancário.
    /// </summary>
    CDB = 1,
    /// <summary>
    /// Letra de Crédito Imobiliário.
    /// </summary>
    LCI = 2,
    /// <summary>
    /// Letra de Crédito do Agronegócio.
    /// </summary>
    LCA = 3,
    /// <summary>
    /// Tesouro Direto.
    /// </summary>
    TesouroDireto = 4,
    /// <summary>
    /// Poupança.
    /// </summary>
    Poupanca = 5,
    /// <summary>
    /// Ações.
    /// </summary>
    Acoes = 6,
    /// <summary>
    /// Fundos de Investimento Imobiliário.
    /// </summary>
    FIIs = 7,
    /// <summary>
    /// Outros tipos de ativos.
    /// </summary>
    Outros = 99
}