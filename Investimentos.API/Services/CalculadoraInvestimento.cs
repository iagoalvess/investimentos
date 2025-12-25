using Investimentos.API.DTOs;
using Investimentos.API.Models;

namespace Investimentos.API.Services;

/// <summary>
/// Serviço para cálculos relacionados a investimentos.
/// </summary>
public class CalculadoraInvestimento : ICalculadoraInvestimento
{
    /// <summary>
    /// Tabela de alíquotas de IOF por dia.
    /// </summary>
    private static readonly Dictionary<int, decimal> TabelaIof = new()
    {
        { 0, 100m }, { 1, 96m }, { 2, 93m }, { 3, 90m }, { 4, 86m }, { 5, 83m },
        { 6, 80m }, { 7, 76m }, { 8, 73m }, { 9, 70m }, { 10, 66m }, { 11, 63m },
        { 12, 60m }, { 13, 56m }, { 14, 53m }, { 15, 50m }, { 16, 46m }, { 17, 43m },
        { 18, 40m }, { 19, 36m }, { 20, 33m }, { 21, 30m }, { 22, 26m }, { 23, 23m },
        { 24, 20m }, { 25, 16m }, { 26, 13m }, { 27, 10m }, { 28, 6m }, { 29, 3m }
    };

    /// <summary>
    /// Calcula a situação atual do investimento com base na configuração.
    /// </summary>
    /// <param name="inv">O investimento a ser calculado.</param>
    /// <param name="config">A configuração atual.</param>
    /// <returns>Um resumo do investimento com cálculos realizados.</returns>
    public ResumoInvestimento CalcularSituacaoAtual(Investimento inv, Configuracao config)
    {
        var dataHoje = DateOnly.FromDateTime(DateTime.Now);
        var diasCorridos = (dataHoje.DayNumber - inv.DataAplicacao.DayNumber);

        var diasUteis = CalcularDiasUteis(inv.DataAplicacao, dataHoje);

        decimal taxaAnualAplicada = 0;
        double fatorExponencial = 0;

        if (inv.RentabilidadeContratada.ToUpper().Contains("CDI"))
        {
            decimal percentualCdi = ExtrairPercentual(inv.RentabilidadeContratada) ?? 100m;
            taxaAnualAplicada = config.TaxaCdiAtual * (percentualCdi / 100m);
        }
        else if (inv.RentabilidadeContratada.ToUpper().Contains("IPCA"))
        {
            decimal taxaFixa = ExtrairNumero(inv.RentabilidadeContratada) ?? 0m;
            taxaAnualAplicada = config.TaxaIpcaAtual + taxaFixa;
        }
        else
        {
            taxaAnualAplicada = ExtrairNumero(inv.RentabilidadeContratada) ?? 10m;
        }

        fatorExponencial = diasUteis / 252.0;
        decimal fatorMultiplicacao = (decimal)Math.Pow((double)(1 + (taxaAnualAplicada / 100m)), fatorExponencial);

        decimal saldoBruto = inv.ValorAplicado * fatorMultiplicacao;
        decimal lucroBruto = saldoBruto - inv.ValorAplicado;

        decimal valorIof = 0;

        if (!inv.IsentoIr && diasCorridos < 30)
        {
            decimal aliquotaIof = TabelaIof.ContainsKey(diasCorridos) ? TabelaIof[diasCorridos] : 0;
            valorIof = lucroBruto * (aliquotaIof / 100m);
        }

        decimal aliquotaIr = 0;
        decimal valorIr = 0;
        decimal baseCalculoIr = lucroBruto - valorIof;

        if (baseCalculoIr < 0) baseCalculoIr = 0;

        if (!inv.IsentoIr)
        {
            aliquotaIr = diasCorridos switch
            {
                <= 180 => 22.5m,
                <= 360 => 20.0m,
                <= 720 => 17.5m,
                _ => 15.0m
            };
            valorIr = baseCalculoIr * (aliquotaIr / 100m);
        }

        decimal totalDescontos = valorIof + valorIr;

        return new ResumoInvestimento
        {
            Investimento = inv,
            SaldoBruto = Math.Round(saldoBruto, 2),
            Lucro = Math.Round(lucroBruto, 2),
            ValorIof = Math.Round(valorIof, 2),
            ImpostoDevido = Math.Round(valorIr, 2),
            SaldoLiquido = Math.Round(saldoBruto - totalDescontos, 2),
            DiasCorridos = diasCorridos,
            AliquotaIrAplicada = aliquotaIr
        };
    }

    /// <summary>
    /// Calcula dias úteis excluindo Sábados e Domingos.
    /// </summary>
    /// <param name="inicio">Data de início.</param>
    /// <param name="fim">Data de fim.</param>
    /// <returns>Número de dias úteis.</returns>
    private static int CalcularDiasUteis(DateOnly inicio, DateOnly fim)
    {
        int uteis = 0;
        var atual = inicio;

        while (atual < fim)
        {
            atual = atual.AddDays(1);
            if (atual.DayOfWeek != DayOfWeek.Saturday && atual.DayOfWeek != DayOfWeek.Sunday)
            {
                uteis++;
            }
        }
        return uteis;
    }

    /// <summary>
    /// Extrai o percentual de uma string.
    /// </summary>
    /// <param name="texto">A string a ser analisada.</param>
    /// <returns>O percentual extraído ou null se não encontrado.</returns>
    private static decimal? ExtrairPercentual(string texto)
    {
        var numeros = new string(texto.Where(c => char.IsDigit(c)).ToArray());
        return decimal.TryParse(numeros, out var val) ? val : null;
    }

    /// <summary>
    /// Extrai um número de uma string.
    /// </summary>
    /// <param name="texto">A string a ser analisada.</param>
    /// <returns>O número extraído ou null se não encontrado.</returns>
    private static decimal? ExtrairNumero(string texto)
    {
        var numeros = new string(texto.Where(c => char.IsDigit(c) || c == ',' || c == '.').ToArray());
        return decimal.TryParse(numeros.Replace(".", ","), out var val) ? val : null;
    }
}