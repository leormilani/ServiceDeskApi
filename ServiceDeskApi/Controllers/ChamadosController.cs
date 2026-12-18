using Microsoft.AspNetCore.Mvc;
using ServiceDeskApi.DTOs;
using ServiceDeskApi.Models;
using ServiceDeskApi.Services;

namespace ServiceDeskApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChamadosController : ControllerBase
{
    private readonly IChamadoService _service;

    public ChamadosController(IChamadoService service)
    {
        _service = service;
    }

    // GET /api/chamados?status=Aberto&prioridade=Alta
   // GET /api/chamados
[HttpGet]
public ActionResult<PagedResultDto<ChamadoResponseDto>> Listar(
    [FromQuery] StatusChamado? status,
    [FromQuery] PrioridadeChamado? prioridade,
    [FromQuery] string? q,
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 10)
{
    var resultado = _service.Listar(status, prioridade, q, page, pageSize);
    return Ok(resultado);

    }

    // GET /api/chamados/{id}
    [HttpGet("{id:guid}")]
    public ActionResult<ChamadoResponseDto> ObterPorId(Guid id)
    {
        var chamado = _service.ObterPorId(id);
        if (chamado is null)
            return NotFound(new { mensagem = "Chamado não encontrado." });

        return Ok(chamado);
    }

    // POST /api/chamados
    [HttpPost]
    public ActionResult<ChamadoResponseDto> Criar([FromBody] CreateChamadoDto dto)
    {
        var criado = _service.Criar(dto);
        return CreatedAtAction(nameof(ObterPorId), new { id = criado.Id }, criado);
    }

    // PATCH /api/chamados/{id}/status
    [HttpPatch("{id:guid}/status")]
    public ActionResult<ChamadoResponseDto> AtualizarStatus(Guid id, [FromBody] UpdateChamadoStatusDto dto)
    {
        var (sucesso, erro, dados) = _service.AtualizarStatus(id, dto);
        if (!sucesso)
        {
            if (erro == "Chamado não encontrado.")
                return NotFound(new { mensagem = erro });

            return BadRequest(new { mensagem = erro });
        }

        return Ok(dados);
    }

    // DELETE /api/chamados/{id}
    [HttpDelete("{id:guid}")]
    public IActionResult Remover(Guid id)
    {
        var removido = _service.Remover(id);
        if (!removido)
            return NotFound(new { mensagem = "Chamado não encontrado." });

        return NoContent();
    }
}