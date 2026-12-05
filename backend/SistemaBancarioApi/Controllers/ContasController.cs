// Importa Convert.
using System;

// Importa List.
using System.Collections.Generic;

// Importa ClaimTypes, usado para ler o Id do usuário de dentro do token.
using System.Security.Claims;

// Importa Task, usado nos métodos assíncronos.
using System.Threading.Tasks;

// Importa Authorize, usado para proteger as rotas.
using Microsoft.AspNetCore.Authorization;

// Importa StatusCodes.
using Microsoft.AspNetCore.Http;

// Importa ControllerBase, ApiController, Route, HttpGet, HttpPost, HttpPut, HttpDelete, FromQuery e ProducesResponseType.
using Microsoft.AspNetCore.Mvc;

// Controller do CRUD de contas bancárias.
// [Authorize] na classe: todas as rotas exigem token; as de escrita exigem também o perfil Administrador.
[ApiController]
[Route("api/contas")]
[Produces("application/json")]
[Authorize]
public class ContasController : ControllerBase
{
    // Guarda o serviço de contas.
    private readonly IContaService contaService;

    // Método construtor: o ASP.NET Core entrega o serviço (injeção de dependência).
    public ContasController(IContaService contaService)
    {
        // Guarda o serviço recebido.
        this.contaService = contaService;
    }

    /// <summary>Lista as contas, com filtro opcional por titular/número e por tipo.</summary>
    /// <param name="busca">Parte do nome do titular ou o número da conta (ex.: "Ana" ou "1001").</param>
    /// <param name="tipo">Corrente, Poupança ou Empresarial.</param>
    /// <response code="200">Lista de contas.</response>
    /// <response code="401">Token ausente, inválido ou expirado.</response>
    [HttpGet]
    [ProducesResponseType(typeof(RespostaApi<List<ContaResponseDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespostaApi<object>), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<RespostaApi<List<ContaResponseDto>>>> Listar([FromQuery] string? busca, [FromQuery] string? tipo)
    {
        // Busca as contas com os filtros recebidos na URL.
        List<ContaResponseDto> contas = await contaService.ListarAsync(busca, tipo);

        // Devolve 200 OK com a lista.
        return Ok(RespostaApi<List<ContaResponseDto>>.Ok(contas, $"{contas.Count} conta(s) encontrada(s)."));
    }

    /// <summary>Abre uma conta nova (somente Administrador). O número da conta é gerado pela API e o gerente responsável é o usuário logado.</summary>
    /// <response code="201">Conta aberta.</response>
    /// <response code="400">Dados inválidos (tipo errado, saldo negativo, limite fora da regra...).</response>
    /// <response code="401">Token ausente, inválido ou expirado.</response>
    /// <response code="403">Usuário sem perfil de Administrador.</response>
    [HttpPost]
    [Authorize(Roles = Perfis.Administrador)]
    [ProducesResponseType(typeof(RespostaApi<ContaResponseDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(RespostaApi<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(RespostaApi<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(RespostaApi<object>), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<RespostaApi<ContaResponseDto>>> Abrir(ContaRequestDto dto)
    {
        // Lê o Id do usuário logado, que vem dentro do token, para ser o gerente responsável.
        int gerenteId = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

        // Abre a conta.
        ContaResponseDto conta = await contaService.AbrirAsync(dto, gerenteId);

        // Devolve 201 Created com a conta nova.
        return StatusCode(StatusCodes.Status201Created, RespostaApi<ContaResponseDto>.Ok(conta, $"Conta {conta.NumeroConta} aberta com sucesso."));
    }

    /// <summary>Altera uma conta (somente Administrador).</summary>
    /// <param name="id">Id da conta.</param>
    /// <param name="dto">Novos dados da conta.</param>
    /// <response code="200">Conta alterada.</response>
    /// <response code="400">Dados inválidos.</response>
    /// <response code="401">Token ausente, inválido ou expirado.</response>
    /// <response code="403">Usuário sem perfil de Administrador.</response>
    /// <response code="404">Conta não existe.</response>
    [HttpPut("{id:int}")]
    [Authorize(Roles = Perfis.Administrador)]
    [ProducesResponseType(typeof(RespostaApi<ContaResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespostaApi<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(RespostaApi<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(RespostaApi<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(RespostaApi<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RespostaApi<ContaResponseDto>>> Atualizar(int id, ContaRequestDto dto)
    {
        // Altera a conta.
        ContaResponseDto conta = await contaService.AtualizarAsync(id, dto);

        // Devolve 200 OK com a conta alterada.
        return Ok(RespostaApi<ContaResponseDto>.Ok(conta, $"Conta {conta.NumeroConta} alterada com sucesso."));
    }

    /// <summary>Encerra (exclui) uma conta com saldo zerado (somente Administrador).</summary>
    /// <param name="id">Id da conta.</param>
    /// <response code="204">Conta encerrada.</response>
    /// <response code="401">Token ausente, inválido ou expirado.</response>
    /// <response code="403">Usuário sem perfil de Administrador.</response>
    /// <response code="404">Conta não existe.</response>
    /// <response code="409">A conta ainda tem saldo.</response>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = Perfis.Administrador)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(RespostaApi<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(RespostaApi<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(RespostaApi<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(RespostaApi<object>), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Encerrar(int id)
    {
        // Encerra a conta.
        await contaService.EncerrarAsync(id);

        // Devolve 204 No Content (deu certo e não há nada para devolver).
        return NoContent();
    }
}
