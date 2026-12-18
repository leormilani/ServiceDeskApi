using System.ComponentModel.DataAnnotations;
using ServiceDeskApi.Models;

namespace ServiceDeskApi.DTOs;

public class CreateChamadoDto
{
    [Required(ErrorMessage = "O nome do cliente é obrigatório.")]
    [StringLength(120, MinimumLength = 2)]
    public string ClienteNome { get; set; } = string.Empty;

    [Required(ErrorMessage = "O título do chamado é obrigatório.")]
    [StringLength(150, MinimumLength = 3)]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "A descrição é obrigatória.")]
    [StringLength(2000, MinimumLength = 5)]
    public string Descricao { get; set; } = string.Empty;

    public PrioridadeChamado Prioridade { get; set; } = PrioridadeChamado.Media;
}

public class UpdateChamadoStatusDto
{
    [Required(ErrorMessage = "O status é obrigatório.")]
    public StatusChamado Status { get; set; }

    [StringLength(2000)]
    public string? Solucao { get; set; }
}

public class ChamadoResponseDto
{
    public Guid Id { get; set; }
    public string ClienteNome { get; set; } = string.Empty;
    public string Titulo { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public PrioridadeChamado Prioridade { get; set; }
    public StatusChamado Status { get; set; }
    public string? Solucao { get; set; }
    public DateTime CriadoEm { get; set; }
    public DateTime? AtualizadoEm { get; set; }
}
public class PagedResultDto<T>
{
    public IEnumerable<T> Items { get; set; } = Enumerable.Empty<T>();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
}
