using System.ComponentModel.DataAnnotations;

namespace ServiceDeskApi.DTOs;

public class CreateComentarioDto
{
    [Required(ErrorMessage = "O nome do autor é obrigatório.")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "O autor deve ter entre 2 e 120 caracteres.")]
    public string Autor { get; set; } = string.Empty;

    [Required(ErrorMessage = "A mensagem do comentário é obrigatória.")]
    [StringLength(2000, MinimumLength = 2, ErrorMessage = "A mensagem deve ter entre 2 e 2000 caracteres.")]
    public string Mensagem { get; set; } = string.Empty;
}

public class ComentarioResponseDto
{
    public Guid Id { get; set; }
    public Guid ChamadoId { get; set; }
    public string Autor { get; set; } = string.Empty;
    public string Mensagem { get; set; } = string.Empty;
    public DateTime CriadoEm { get; set; }
}