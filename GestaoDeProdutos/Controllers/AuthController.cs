// Importa Convert.
using System;

// Importa ClaimTypes, usado para ler o Id do usuário de dentro do token.
using System.Security.Claims;

// Importa Task, usado nos métodos assíncronos.
using System.Threading.Tasks;

// Importa Authorize e AllowAnonymous, usados para proteger as rotas.
using Microsoft.AspNetCore.Authorization;

// Importa StatusCodes.
using Microsoft.AspNetCore.Http;

// Importa ControllerBase, ApiController, Route, HttpPost, HttpGet e ProducesResponseType.
using Microsoft.AspNetCore.Mvc;

// Controller de autenticação: login, cadastro e "quem sou eu".
[ApiController]
[Route("api/auth")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    // Guarda o serviço de autenticação.
    private readonly IAuthService authService;

    // Método construtor: o ASP.NET Core entrega o serviço (injeção de dependência).
    public AuthController(IAuthService authService)
    {
        // Guarda o serviço recebido.
        this.authService = authService;
    }

    /// <summary>Faz login com e-mail e senha e devolve o token JWT.</summary>
    /// <response code="200">Login feito; o token vem em "dados.token".</response>
    /// <response code="400">Dados inválidos (e-mail vazio, formato errado...).</response>
    /// <response code="401">E-mail ou senha inválidos.</response>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(RespostaApi<TokenDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespostaApi<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(RespostaApi<object>), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<RespostaApi<TokenDto>>> Login(LoginDto dto)
    {
        // Confere as credenciais e gera o token; se estiverem erradas, o middleware devolve 401.
        TokenDto token = await authService.LoginAsync(dto);

        // Devolve 200 OK com o token.
        return Ok(RespostaApi<TokenDto>.Ok(token, "Login realizado com sucesso."));
    }

    /// <summary>Cria uma conta nova com o perfil "Comum" (só consulta).</summary>
    /// <response code="201">Usuário criado.</response>
    /// <response code="400">Dados inválidos (senha fraca, e-mail inválido...).</response>
    /// <response code="409">E-mail já cadastrado.</response>
    [HttpPost("registrar")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(RespostaApi<UsuarioDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(RespostaApi<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(RespostaApi<object>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RespostaApi<UsuarioDto>>> Registrar(RegistroDto dto)
    {
        // Cadastra o usuário.
        UsuarioDto usuario = await authService.RegistrarAsync(dto);

        // Devolve 201 Created com o usuário criado.
        return StatusCode(StatusCodes.Status201Created, RespostaApi<UsuarioDto>.Ok(usuario, "Usuário cadastrado com sucesso."));
    }

    /// <summary>Devolve os dados do usuário dono do token enviado.</summary>
    /// <response code="200">Dados do usuário logado.</response>
    /// <response code="401">Token ausente, inválido ou expirado.</response>
    [HttpGet("eu")]
    [Authorize]
    [ProducesResponseType(typeof(RespostaApi<UsuarioDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespostaApi<object>), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<RespostaApi<UsuarioDto>>> Eu()
    {
        // Lê o Id do usuário que veio dentro do token.
        string? idEmTexto = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        // Converte o Id para número.
        int id = Convert.ToInt32(idEmTexto);

        // Busca os dados do usuário.
        UsuarioDto usuario = await authService.BuscarUsuarioAsync(id);

        // Devolve 200 OK com os dados.
        return Ok(RespostaApi<UsuarioDto>.Ok(usuario, "Usuário encontrado."));
    }
}
