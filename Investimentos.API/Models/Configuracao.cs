using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Investimentos.API.Models;

/// <summary>
/// Representa as configurações para investimentos.
/// </summary>
public class Configuracao
{
    [Key]
    /// <summary>
    /// Obtém ou define a taxa CDI atual. Armazenada com 4 casas decimais (ex: 12.7500).
    /// </summary>
    public int Id { get; set; }

    [Required]
    [Column(TypeName = "decimal(10,4)")]
    /// <summary>
    /// Obtém ou define a taxa CDI atual. Armazenada com 4 casas decimais (ex: 12.7500).
    /// </summary>
    public decimal TaxaCdiAtual { get; set; }

    [Required]
    [Column(TypeName = "decimal(10,4)")]
    /// <summary>
    /// Obtém ou define a taxa IPCA atual.
    /// </summary>
    public decimal TaxaIpcaAtual { get; set; }

    /// <summary>
    /// Obtém ou define a data da última atualização para verificar se os dados estão desatualizados.
    /// </summary>
    public DateTime UltimaAtualizacao { get; set; } = DateTime.UtcNow;
}