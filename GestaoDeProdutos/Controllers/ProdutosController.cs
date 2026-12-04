// Importa List.
using System.Collections.Generic;

// Importa Task, usado nos métodos assíncronos.
using System.Threading.Tasks;

// Importa Authorize, usado para proteger as rotas.
using Microsoft.AspNetCore.Authorization;

// Importa StatusCodes.
using Microsoft.AspNetCore.Http;

// Importa ControllerBase, ApiController, Route, HttpGet, HttpPost, HttpPut, HttpDelete, FromQuery e ProducesResponseType.
using Microsoft.AspNetCore.Mvc;

// Controller do CRUD de produtos.
// [Authorize] na classe: todas as rotas exigem token; as de escrita exigem também o perfil Administrador.
[ApiController]
[Route("api/produtos")]
[Produces("application/json")]
[Authorize]
public class ProdutosController : ControllerBase
{
    // Guarda o serviço de produtos.
    private readonly IProdutoService produtoService;

    // Método construtor: o ASP.NET Core entrega o serviço (injeção de dependência).
    public ProdutosController(IProdutoService produtoService)
    {
        // Guarda o serviço recebido.
        this.produtoService = produtoService;
    }

    /// <summary>Lista os produtos, com filtro opcional por nome e por categoria.</summary>
    /// <param name="busca">Parte do nome do produto (ex.: "note").</param>
    /// <param name="categoriaId">Id da categoria.</param>
    /// <response code="200">Lista de produtos.</response>
    /// <response code="401">Token ausente ou inválido.</response>
    [HttpGet]
    [ProducesResponseType(typeof(RespostaApi<List<ProdutoResponseDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespostaApi<object>), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<RespostaApi<List<ProdutoResponseDto>>>> Listar([FromQuery] string? busca, [FromQuery] int? categoriaId)
    {
        // Busca os produtos com os filtros recebidos na URL.
        List<ProdutoResponseDto> produtos = await produtoService.ListarAsync(busca, categoriaId);

        // Devolve 200 OK com a lista.
        return Ok(RespostaApi<List<ProdutoResponseDto>>.Ok(produtos, $"{produtos.Count} produto(s) encontrado(s)."));
    }

    /// <summary>Busca um produto pelo Id.</summary>
    /// <response code="200">Produto encontrado.</response>
    /// <response code="404">Produto não existe.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(RespostaApi<ProdutoResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespostaApi<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RespostaApi<ProdutoResponseDto>>> BuscarPorId(int id)
    {
        // Busca o produto; se não existir, o middleware devolve 404.
        ProdutoResponseDto produto = await produtoService.BuscarPorIdAsync(id);

        // Devolve 200 OK com o produto.
        return Ok(RespostaApi<ProdutoResponseDto>.Ok(produto, "Produto encontrado."));
    }

    /// <summary>Cadastra um produto (somente Administrador).</summary>
    /// <response code="201">Produto criado.</response>
    /// <response code="400">Dados inválidos.</response>
    /// <response code="403">Usuário sem perfil de Administrador.</response>
    /// <response code="404">Categoria informada não existe.</response>
    /// <response code="409">Já existe um produto com esse nome.</response>
    [HttpPost]
    [Authorize(Roles = Perfis.Administrador)]
    [ProducesResponseType(typeof(RespostaApi<ProdutoResponseDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(RespostaApi<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(RespostaApi<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(RespostaApi<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(RespostaApi<object>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RespostaApi<ProdutoResponseDto>>> Criar(ProdutoRequestDto dto)
    {
        // Cadastra o produto.
        ProdutoResponseDto produto = await produtoService.CriarAsync(dto);

        // Devolve 201 Created com o endereço do produto novo no cabeçalho "Location".
        return CreatedAtAction(nameof(BuscarPorId), new { id = produto.Id }, RespostaApi<ProdutoResponseDto>.Ok(produto, "Produto cadastrado com sucesso."));
    }

    /// <summary>Altera um produto (somente Administrador).</summary>
    /// <response code="200">Produto alterado.</response>
    /// <response code="400">Dados inválidos.</response>
    /// <response code="403">Usuário sem perfil de Administrador.</response>
    /// <response code="404">Produto ou categoria não existe.</response>
    /// <response code="409">Já existe outro produto com esse nome.</response>
    [HttpPut("{id:int}")]
    [Authorize(Roles = Perfis.Administrador)]
    [ProducesResponseType(typeof(RespostaApi<ProdutoResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespostaApi<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(RespostaApi<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(RespostaApi<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(RespostaApi<object>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RespostaApi<ProdutoResponseDto>>> Atualizar(int id, ProdutoRequestDto dto)
    {
        // Altera o produto.
        ProdutoResponseDto produto = await produtoService.AtualizarAsync(id, dto);

        // Devolve 200 OK com o produto alterado.
        return Ok(RespostaApi<ProdutoResponseDto>.Ok(produto, "Produto alterado com sucesso."));
    }

    /// <summary>Exclui um produto (somente Administrador).</summary>
    /// <response code="204">Produto excluído.</response>
    /// <response code="403">Usuário sem perfil de Administrador.</response>
    /// <response code="404">Produto não existe.</response>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = Perfis.Administrador)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(RespostaApi<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(RespostaApi<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remover(int id)
    {
        // Exclui o produto.
        await produtoService.RemoverAsync(id);

        // Devolve 204 No Content (deu certo e não há nada para devolver).
        return NoContent();
    }
}
