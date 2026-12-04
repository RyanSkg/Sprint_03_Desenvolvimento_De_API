// Importa List.
using System.Collections.Generic;

// Importa Task, usado nos métodos assíncronos.
using System.Threading.Tasks;

// Importa Authorize, usado para proteger as rotas.
using Microsoft.AspNetCore.Authorization;

// Importa StatusCodes.
using Microsoft.AspNetCore.Http;

// Importa ControllerBase, ApiController, Route, HttpGet, HttpPost, HttpPut, HttpDelete e ProducesResponseType.
using Microsoft.AspNetCore.Mvc;

// Controller do CRUD de categorias.
// [Authorize] na classe: todas as rotas exigem token; as de escrita exigem também o perfil Administrador.
[ApiController]
[Route("api/categorias")]
[Produces("application/json")]
[Authorize]
public class CategoriasController : ControllerBase
{
    // Guarda o serviço de categorias.
    private readonly ICategoriaService categoriaService;

    // Método construtor: o ASP.NET Core entrega o serviço (injeção de dependência).
    public CategoriasController(ICategoriaService categoriaService)
    {
        // Guarda o serviço recebido.
        this.categoriaService = categoriaService;
    }

    /// <summary>Lista todas as categorias.</summary>
    /// <response code="200">Lista de categorias.</response>
    /// <response code="401">Token ausente ou inválido.</response>
    [HttpGet]
    [ProducesResponseType(typeof(RespostaApi<List<CategoriaResponseDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespostaApi<object>), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<RespostaApi<List<CategoriaResponseDto>>>> Listar()
    {
        // Busca as categorias.
        List<CategoriaResponseDto> categorias = await categoriaService.ListarAsync();

        // Devolve 200 OK com a lista.
        return Ok(RespostaApi<List<CategoriaResponseDto>>.Ok(categorias, $"{categorias.Count} categoria(s) encontrada(s)."));
    }

    /// <summary>Busca uma categoria pelo Id.</summary>
    /// <response code="200">Categoria encontrada.</response>
    /// <response code="404">Categoria não existe.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(RespostaApi<CategoriaResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespostaApi<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RespostaApi<CategoriaResponseDto>>> BuscarPorId(int id)
    {
        // Busca a categoria; se não existir, o middleware devolve 404.
        CategoriaResponseDto categoria = await categoriaService.BuscarPorIdAsync(id);

        // Devolve 200 OK com a categoria.
        return Ok(RespostaApi<CategoriaResponseDto>.Ok(categoria, "Categoria encontrada."));
    }

    /// <summary>Cadastra uma categoria (somente Administrador).</summary>
    /// <response code="201">Categoria criada.</response>
    /// <response code="400">Dados inválidos.</response>
    /// <response code="403">Usuário sem perfil de Administrador.</response>
    /// <response code="409">Já existe uma categoria com esse nome.</response>
    [HttpPost]
    [Authorize(Roles = Perfis.Administrador)]
    [ProducesResponseType(typeof(RespostaApi<CategoriaResponseDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(RespostaApi<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(RespostaApi<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(RespostaApi<object>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RespostaApi<CategoriaResponseDto>>> Criar(CategoriaRequestDto dto)
    {
        // Cadastra a categoria.
        CategoriaResponseDto categoria = await categoriaService.CriarAsync(dto);

        // Devolve 201 Created com o endereço da categoria nova no cabeçalho "Location".
        return CreatedAtAction(nameof(BuscarPorId), new { id = categoria.Id }, RespostaApi<CategoriaResponseDto>.Ok(categoria, "Categoria cadastrada com sucesso."));
    }

    /// <summary>Altera uma categoria (somente Administrador).</summary>
    /// <response code="200">Categoria alterada.</response>
    /// <response code="400">Dados inválidos.</response>
    /// <response code="403">Usuário sem perfil de Administrador.</response>
    /// <response code="404">Categoria não existe.</response>
    /// <response code="409">Já existe outra categoria com esse nome.</response>
    [HttpPut("{id:int}")]
    [Authorize(Roles = Perfis.Administrador)]
    [ProducesResponseType(typeof(RespostaApi<CategoriaResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespostaApi<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(RespostaApi<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(RespostaApi<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(RespostaApi<object>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RespostaApi<CategoriaResponseDto>>> Atualizar(int id, CategoriaRequestDto dto)
    {
        // Altera a categoria.
        CategoriaResponseDto categoria = await categoriaService.AtualizarAsync(id, dto);

        // Devolve 200 OK com a categoria alterada.
        return Ok(RespostaApi<CategoriaResponseDto>.Ok(categoria, "Categoria alterada com sucesso."));
    }

    /// <summary>Exclui uma categoria sem produtos (somente Administrador).</summary>
    /// <response code="204">Categoria excluída.</response>
    /// <response code="403">Usuário sem perfil de Administrador.</response>
    /// <response code="404">Categoria não existe.</response>
    /// <response code="409">A categoria ainda tem produtos.</response>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = Perfis.Administrador)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(RespostaApi<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(RespostaApi<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(RespostaApi<object>), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Remover(int id)
    {
        // Exclui a categoria.
        await categoriaService.RemoverAsync(id);

        // Devolve 204 No Content (deu certo e não há nada para devolver).
        return NoContent();
    }
}
