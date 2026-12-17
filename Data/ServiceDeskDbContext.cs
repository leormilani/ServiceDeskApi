using Microsoft.EntityFrameworkCore;
using ServiceDeskApi.Models;

namespace ServiceDeskApi.Data;

public class ServiceDeskDbContext : DbContext
{
    public ServiceDeskDbContext(DbContextOptions<ServiceDeskDbContext> options)
        : base(options)
    {
    }

    public DbSet<Chamado> Chamados => Set<Chamado>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Chamado>(entity =>
        {
            entity.HasKey(c => c.Id);

            entity.Property(c => c.ClienteNome)
                .IsRequired()
                .HasMaxLength(120);

            entity.Property(c => c.Titulo)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(c => c.Descricao)
                .IsRequired()
                .HasMaxLength(2000);

            // Salva os Enums como texto no banco (mais legível ao inspecionar o SQLite)
            entity.Property(c => c.Prioridade)
                .HasConversion<string>()
                .HasMaxLength(20);

            entity.Property(c => c.Status)
                .HasConversion<string>()
                .HasMaxLength(20);

            entity.Property(c => c.Solucao)
                .HasMaxLength(2000);

            entity.Property(c => c.CriadoEm)
                .IsRequired();
        });
    }
}