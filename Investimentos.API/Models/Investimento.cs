using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Investimentos.API.Models;

/// <summary>
/// Representa um investimento financeiro.
/// </summary>
public class Investimento
{
    [Key]
    /// <summary>
    /// Obtém ou define o identificador único do investimento.
    /// </summary>
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    /// <summary>
    /// Obtém ou define a instituição financeira. Ex: "Banco Inter".
    /// </summary>
    public required string Instituicao { get; set; }

    [Required]
    /// <summary>
    /// Obtém ou define o tipo de ativo do investimento.
    /// </summary>
    public TipoAtivo Tipo { get; set; }

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    /// <summary>
    /// Obtém ou define o valor aplicado no investimento. Define precisão monetária no Postgres.
    /// </summary>
    public decimal ValorAplicado { get; set; }

    [Required]
    /// <summary>
    /// Obtém ou define a data de aplicação do investimento. DateOnly é ideal para datas financeiras.
    /// </summary>
    public DateOnly DataAplicacao { get; set; }

    [Required]
    /// <summary>
    /// Obtém ou define a data de vencimento do investimento.
    /// </summary>
    public DateOnly DataVencimento { get; set; }

    [Required]
    [MaxLength(50)]
    /// <summary>
    /// Obtém ou define a rentabilidade contratada. Ex: "100% CDI".
    /// </summary>
    public required string RentabilidadeContratada { get; set; }

    /// <summary>
    /// Obtém ou define se o investimento é isento de imposto de renda.
    /// </summary>
    public bool IsentoIr { get; set; }
}