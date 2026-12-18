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
    public DbSet<ComentarioChamado> Comentarios => Set<ComentarioChamado>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ComentarioChamado>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Autor).IsRequired().HasMaxLength(120);
            entity.Property(c => c.Mensagem).IsRequired().HasMaxLength(2000);
            entity.Property(c => c.CriadoEm).IsRequired();

            entity.HasOne(c => c.Chamado)
                .WithMany(ch => ch.Comentarios)
                .HasForeignKey(c => c.ChamadoId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}