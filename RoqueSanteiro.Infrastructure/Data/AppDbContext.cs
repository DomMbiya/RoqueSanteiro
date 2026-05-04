using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RoqueSanteiro.Domain.Entities;

namespace RoqueSanteiro.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Produto> Produtos { get; set; }
    public DbSet<Supermercado> Supermercados { get; set; }
    public DbSet<Preco> Precos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Produto>()
            .HasKey(p => p.Id);

        modelBuilder.Entity<Supermercado>()
            .HasKey(s => s.Id);

        modelBuilder.Entity<Preco>()
            .HasKey(p => p.Id);

        modelBuilder.Entity<Preco>()
            .HasOne<Produto>()
            .WithMany()
            .HasForeignKey(p => p.ProdutoId);

        modelBuilder.Entity<Preco>()
            .HasOne<Supermercado>()
            .WithMany()
            .HasForeignKey(p => p.SupermercadoId);
    }
}