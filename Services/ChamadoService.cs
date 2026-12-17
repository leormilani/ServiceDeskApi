using ServiceDeskApi.Data;
using ServiceDeskApi.DTOs;
using ServiceDeskApi.Models;

namespace ServiceDeskApi.Services;

public interface IChamadoService
{
    IEnumerable<ChamadoResponseDto> Listar(StatusChamado? status, PrioridadeChamado? prioridade);
    ChamadoResponseDto? ObterPorId(Guid id);
    ChamadoResponseDto Criar(CreateChamadoDto dto);
    (bool Sucesso, string? Erro, ChamadoResponseDto? Dados) AtualizarStatus(Guid id, UpdateChamadoStatusDto dto);
    bool Remover(Guid id);
}

public class ChamadoService : IChamadoService
{
    private readonly ServiceDeskDbContext _context;

    public ChamadoService(ServiceDeskDbContext context)
    {
        _context = context;
    }

    public IEnumerable<ChamadoResponseDto> Listar(StatusChamado? status, PrioridadeChamado? prioridade)
    {
        var query = _context.Chamados.AsQueryable();

        if (status.HasValue)
            query = query.Where(c => c.Status == status.Value);

        if (prioridade.HasValue)
            query = query.Where(c => c.Prioridade == prioridade.Value);

        return query
            .OrderByDescending(c => c.CriadoEm)
            .AsEnumerable()
            .Select(MapToDto);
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