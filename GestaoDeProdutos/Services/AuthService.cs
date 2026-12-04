// Importa DateTime.
using System;

// Importa Task, usado nos métodos assíncronos.
using System.Threading.Tasks;

// Importa PasswordHasher e PasswordVerificationResult, usados para criptografar e conferir senhas.
using Microsoft.AspNetCore.Identity;

// Implementa o login e o cadastro de usuários.
public class AuthService : IAuthService
{
    // Guarda o repositório de usuários.
    private readonly IUsuarioRepository repositorio;

    // Guarda o serviço que gera o token.
    private readonly ITokenService tokenService;

    // Guarda o objeto que cria e confere os hashes das senhas.
    private readonly PasswordHasher<Usuario> hasher = new PasswordHasher<Usuario>();

    // Método construtor: o ASP.NET Core entrega as dependências (injeção de dependência).
    public AuthService(IUsuarioRepository repositorio, ITokenService tokenService)
    {
        // Guarda o repositório.
        this.repositorio = repositorio;

        // Guarda o serviço de token.
        this.tokenService = tokenService;
    }

    // Confere e-mail e senha e devolve o token JWT.
    public async Task<TokenDto> LoginAsync(LoginDto dto)
    {
        // Busca o usuário pelo e-mail (sem espaços e em minúsculas).
        Usuario? usuario = await repositorio.BuscarPorEmailAsync(NormalizarEmail(dto.Email));

        // Verifica se o usuário não existe.
        if (usuario == null)
        {
            // Lança o erro com mensagem genérica, para não revelar quais e-mails existem.
            throw new CredenciaisInvalidasException("E-mail ou senha inválidos.");
        }

        // Compara a senha digitada com o hash salvo no banco.
        PasswordVerificationResult resultado = hasher.VerifyHashedPassword(usuario, usuario.SenhaHash, dto.Senha);

        // Verifica se a senha não bate.
        if (resultado == PasswordVerificationResult.Failed)
        {
            // Lança o mesmo erro genérico.
            throw new CredenciaisInvalidasException("E-mail ou senha inválidos.");
        }

        // Gera e devolve o token.
        return tokenService.GerarToken(usuario);
    }

    // Cadastra um usuário novo com o perfil "Comum".
    public async Task<UsuarioDto> RegistrarAsync(RegistroDto dto)
    {
        // Deixa o e-mail sem espaços e em minúsculas.
        string email = NormalizarEmail(dto.Email);

        // Verifica se o e-mail já está em uso.
        if (await repositorio.ExisteComEmailAsync(email))
        {
            // Lança um erro avisando que o e-mail repetiu.
            throw new RegraDeNegocioException("Este e-mail já está cadastrado.");
        }

        // Cria o usuário; todo cadastro público entra como "Comum" (só o admin cadastra produtos).
        Usuario usuario = new Usuario
        {
            Nome = dto.Nome.Trim(),
            Email = email,
            Perfil = Perfis.Comum,
            DataDeCadastro = DateTime.Now
        };

        // Guarda só o hash da senha.
        usuario.SenhaHash = hasher.HashPassword(usuario, dto.Senha);

        // Salva no banco.
        await repositorio.AdicionarAsync(usuario);

        // Devolve os dados do usuário criado (sem a senha).
        return ConverterParaDto(usuario);
    }

    // Busca os dados do usuário pelo Id.
    public async Task<UsuarioDto> BuscarUsuarioAsync(int id)
    {
        // Busca o usuário no banco.
        Usuario? usuario = await repositorio.BuscarPorIdAsync(id);

        // Verifica se não encontrou.
        if (usuario == null)
        {
            // Lança um erro avisando que o usuário não existe.
            throw new RecursoNaoEncontradoException($"O usuário {id} não foi encontrado.");
        }

        // Devolve o usuário convertido.
        return ConverterParaDto(usuario);
    }

    // Deixa o e-mail sem espaços e em minúsculas, para "Admin@X.com" e "admin@x.com" serem o mesmo login.
    private static string NormalizarEmail(string email)
    {
        // Devolve o e-mail normalizado.
        return email.Trim().ToLowerInvariant();
    }

    // Converte a entidade para o DTO de resposta.
    private static UsuarioDto ConverterParaDto(Usuario usuario)
    {
        // Cria o DTO copiando os dados da entidade.
        return new UsuarioDto { Id = usuario.Id, Nome = usuario.Nome, Email = usuario.Email, Perfil = usuario.Perfil };
    }
}
