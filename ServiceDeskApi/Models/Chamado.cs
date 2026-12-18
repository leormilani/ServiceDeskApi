namespace ServiceDeskApi.Models;

public class Chamado
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string ClienteNome { get; set; } = string.Empty;
    public string Titulo { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public PrioridadeChamado Prioridade { get; set; } = PrioridadeChamado.Media;
    public StatusChamado Status { get; set; } = StatusChamado.Aberto;
    public string? Solucao { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    public DateTime? AtualizadoEm { get; set; }
    public List<ComentarioChamado> Comentarios { get; set; } = new();
}