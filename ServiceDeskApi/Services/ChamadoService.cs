using Microsoft.EntityFrameworkCore;
using ServiceDeskApi.Data;
using ServiceDeskApi.DTOs;
using ServiceDeskApi.Models;

namespace ServiceDeskApi.Services;

public interface IChamadoService
{
    PagedResultDto<ChamadoResponseDto> Listar(
        StatusChamado? status,
        PrioridadeChamado? prioridade,
        string? q,
        int page = 1,
        int pageSize = 10);

    ChamadoResponseDto? ObterPorId(Guid id);
    ChamadoResponseDto Criar(CreateChamadoDto dto);
    (bool Sucesso, string? Erro, ChamadoResponseDto? Dados) AtualizarStatus(Guid id, UpdateChamadoStatusDto dto);
    bool Remover(Guid id);

    (bool ChamadoExiste, ComentarioResponseDto? Comentario) AdicionarComentario(Guid chamadoId, CreateComentarioDto dto);
    (bool ChamadoExiste, IEnumerable<ComentarioResponseDto> Comentarios) ListarComentarios(Guid chamadoId);
}

public class ChamadoService : IChamadoService
{
    private readonly ServiceDeskDbContext _context;

    public ChamadoService(ServiceDeskDbContext context)
    {
        _context = context;
    }

    public PagedResultDto<ChamadoResponseDto> Listar(
        StatusChamado? status,
        PrioridadeChamado? prioridade,
        string? q,
        int page = 1,
        int pageSize = 10)
    {
        page = page < 1 ? 1 : page;
        pageSize = pageSize < 1 ? 10 : Math.Min(pageSize, 50);

        var query = _context.Chamados.AsNoTracking().AsQueryable();

        if (status.HasValue)
            query = query.Where(c => c.Status == status.Value);

        if (prioridade.HasValue)
            query = query.Where(c => c.Prioridade == prioridade.Value);

        if (!string.IsNullOrWhiteSpace(q))
        {
            var termo = q.Trim().ToLower();
            query = query.Where(c =>
                c.ClienteNome.ToLower().Contains(termo) ||
                c.Titulo.ToLower().Contains(termo) ||
                c.Descricao.ToLower().Contains(termo));
        }

        var totalCount = query.Count();
        var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize);

        var chamados = query
            .OrderByDescending(c => c.CriadoEm)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return new PagedResultDto<ChamadoResponseDto>
        {
            Items = chamados.Select(MapToDto),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        };
    }

    public ChamadoResponseDto? ObterPorId(Guid id)
    {
        var chamado = _context.Chamados.FirstOrDefault(c => c.Id == id);
        return chamado is null ? null : MapToDto(chamado);
    }

    public ChamadoResponseDto Criar(CreateChamadoDto dto)
    {
        var chamado = new Chamado
        {
            ClienteNome = dto.ClienteNome.Trim(),
            Titulo = dto.Titulo.Trim(),
            Descricao = dto.Descricao.Trim(),
            Prioridade = dto.Prioridade,
            Status = StatusChamado.Aberto,
            CriadoEm = DateTime.UtcNow
        };

        _context.Chamados.Add(chamado);
        _context.SaveChanges();

        return MapToDto(chamado);
    }

    public (bool Sucesso, string? Erro, ChamadoResponseDto? Dados) AtualizarStatus(Guid id, UpdateChamadoStatusDto dto)
    {
        var chamado = _context.Chamados.FirstOrDefault(c => c.Id == id);
        if (chamado is null)
            return (false, "Chamado não encontrado.", null);

        if (dto.Status == StatusChamado.Resolvido && string.IsNullOrWhiteSpace(dto.Solucao))
            return (false, "Informe a solução antes de marcar o chamado como Resolvido.", null);

        chamado.Status = dto.Status;
        if (!string.IsNullOrWhiteSpace(dto.Solucao))
            chamado.Solucao = dto.Solucao.Trim();

        chamado.AtualizadoEm = DateTime.UtcNow;
        _context.SaveChanges();

        return (true, null, MapToDto(chamado));
    }

    public bool Remover(Guid id)
    {
        var chamado = _context.Chamados.FirstOrDefault(c => c.Id == id);
        if (chamado is null)
            return false;

        _context.Chamados.Remove(chamado);
        _context.SaveChanges();
        return true;
    }

    public (bool ChamadoExiste, ComentarioResponseDto? Comentario) AdicionarComentario(Guid chamadoId, CreateComentarioDto dto)
    {
        var chamadoExiste = _context.Chamados.AsNoTracking().Any(c => c.Id == chamadoId);
        if (!chamadoExiste)
            return (false, null);

        var comentario = new ComentarioChamado
        {
            ChamadoId = chamadoId,
            Autor = dto.Autor.Trim(),
            Mensagem = dto.Mensagem.Trim(),
            CriadoEm = DateTime.UtcNow
        };

        _context.Comentarios.Add(comentario);
        _context.SaveChanges();

        return (true, new ComentarioResponseDto
        {
            Id = comentario.Id,
            ChamadoId = comentario.ChamadoId,
            Autor = comentario.Autor,
            Mensagem = comentario.Mensagem,
            CriadoEm = comentario.CriadoEm
        });
    }

    public (bool ChamadoExiste, IEnumerable<ComentarioResponseDto> Comentarios) ListarComentarios(Guid chamadoId)
    {
        var chamadoExiste = _context.Chamados.AsNoTracking().Any(c => c.Id == chamadoId);
        if (!chamadoExiste)
            return (false, Enumerable.Empty<ComentarioResponseDto>());

        var comentarios = _context.Comentarios
            .AsNoTracking()
            .Where(c => c.ChamadoId == chamadoId)
            .OrderBy(c => c.CriadoEm)
            .Select(c => new ComentarioResponseDto
            {
                Id = c.Id,
                ChamadoId = c.ChamadoId,
                Autor = c.Autor,
                Mensagem = c.Mensagem,
                CriadoEm = c.CriadoEm
            })
            .ToList();

        return (true, comentarios);
    }

    private static ChamadoResponseDto MapToDto(Chamado c) => new()
    {
        Id = c.Id,
        ClienteNome = c.ClienteNome,
        Titulo = c.Titulo,
        Descricao = c.Descricao,
        Prioridade = c.Prioridade,
        Status = c.Status,
        Solucao = c.Solucao,
        CriadoEm = c.CriadoEm,
        AtualizadoEm = c.AtualizadoEm
    };
}