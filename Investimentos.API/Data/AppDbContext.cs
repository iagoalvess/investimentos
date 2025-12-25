using Investimentos.API.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace Investimentos.API.Data;

/// <summary>
/// Contexto de banco de dados para a aplicação de investimentos.
/// </summary>
public class AppDbContext : DbContext
{
    /// <summary>
    /// Inicializa uma nova instância do contexto de banco de dados.
    /// </summary>
    /// <param name="options">Opções para configurar o contexto.</param>
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// Obtém ou define o conjunto de investimentos.
    /// </summary>
    public DbSet<Investimento> Investimentos { get; set; }

    /// <summary>
    /// Obtém ou define o conjunto de configurações.
    /// </summary>
    public DbSet<Configuracao> Configuracoes { get; set; }

    /// <summary>
    /// Configura o modelo de dados para o contexto.
    /// </summary>
    /// <param name="modelBuilder">O construtor de modelo.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Investimento>()
            .Property(i => i.Tipo)
            .HasConversion<string>();

        modelBuilder.Entity<Configuracao>().HasData(
            new Configuracao
            {
                Id = 1,
                TaxaCdiAtual = 10.75m,
                TaxaIpcaAtual = 4.50m,
                UltimaAtualizacao = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}