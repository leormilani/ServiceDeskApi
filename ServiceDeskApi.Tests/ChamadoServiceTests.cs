using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using ServiceDeskApi.Data;
using ServiceDeskApi.DTOs;
using ServiceDeskApi.Models;
using ServiceDeskApi.Services;
using Xunit;

namespace ServiceDeskApi.Tests;

public class ChamadoServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly ServiceDeskDbContext _context;
    private readonly ChamadoService _service;

    public ChamadoServiceTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<ServiceDeskDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new ServiceDeskDbContext(options);
        _context.Database.EnsureCreated();

        _service = new ChamadoService(_context);
    }

    [Fact]
    public void Criar_DeveCriarChamadoComStatusAbertoETrim()
    {
        var dto = new CreateChamadoDto
        {
            ClienteNome = "  Clínica Teste  ",
            Titulo = "  Erro no login  ",
            Descricao = "  Tela congela ao clicar em entrar.  ",
            Prioridade = PrioridadeChamado.Alta
        };

        var resultado = _service.Criar(dto);

        Assert.NotEqual(Guid.Empty, resultado.Id);
        Assert.Equal("Clínica Teste", resultado.ClienteNome);
        Assert.Equal("Erro no login", resultado.Titulo);
        Assert.Equal(StatusChamado.Aberto, resultado.Status);
        Assert.Equal(PrioridadeChamado.Alta, resultado.Prioridade);
    }

    [Fact]
    public void AtualizarStatus_ParaResolvidoSemSolucao_DeveFalhar()
    {
        var criado = _service.Criar(new CreateChamadoDto
        {
            ClienteNome = "Cliente A",
            Titulo = "Falha de impressão",
            Descricao = "Não imprime etiqueta",
            Prioridade = PrioridadeChamado.Media
        });

        var (sucesso, erro, dados) = _service.AtualizarStatus(
            criado.Id,
            new UpdateChamadoStatusDto
            {
                Status = StatusChamado.Resolvido,
                Solucao = "   "
            });

        Assert.False(sucesso);
        Assert.NotNull(erro);
        Assert.Null(dados);
    }

    [Fact]
    public void Listar_DeveFiltrarPorTextoEPaginar()
    {
        _service.Criar(new CreateChamadoDto
        {
            ClienteNome = "Clínica Alpha",
            Titulo = "Falha ao emitir relatório",
            Descricao = "PDF não abre",
            Prioridade = PrioridadeChamado.Alta
        });

        _service.Criar(new CreateChamadoDto
        {
            ClienteNome = "Loja Beta",
            Titulo = "Cadastro de usuário",
            Descricao = "Campo de CEP inválido",
            Prioridade = PrioridadeChamado.Baixa
        });

        var pagina = _service.Listar(
            status: null,
            prioridade: null,
            q: "relatório",
            page: 1,
            pageSize: 10);

        Assert.Equal(1, pagina.TotalCount);
        Assert.Equal(1, pagina.TotalPages);
        Assert.Single(pagina.Items);
        Assert.Equal("Clínica Alpha", pagina.Items.First().ClienteNome);
    }

    [Fact]
    public void AdicionarEListarComentarios_DevePersistirEmOrdem()
    {
        var chamado = _service.Criar(new CreateChamadoDto
        {
            ClienteNome = "Empresa X",
            Titulo = "Lentidão no sistema",
            Descricao = "Consulta demora mais de 10s",
            Prioridade = PrioridadeChamado.Alta
        });

        var (existe1, c1) = _service.AdicionarComentario(chamado.Id, new CreateComentarioDto
        {
            Autor = "Ana",
            Mensagem = "Verificando índices no banco."
        });

        var (existe2, c2) = _service.AdicionarComentario(chamado.Id, new CreateComentarioDto
        {
            Autor = "Carlos",
            Mensagem = "Índice criado em ambiente de teste."
        });

        var (encontrado, lista) = _service.ListarComentarios(chamado.Id);

        Assert.True(existe1);
        Assert.True(existe2);
        Assert.True(encontrado);
        Assert.NotNull(c1);
        Assert.NotNull(c2);
        Assert.Equal(2, lista.Count());
        Assert.Equal("Ana", lista.First().Autor);
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }
}