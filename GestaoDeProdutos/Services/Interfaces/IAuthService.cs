// Importa Task, usado nos métodos assíncronos.
using System.Threading.Tasks;

// Define o "contrato" de login e cadastro de usuários.
public interface IAuthService
{
    // Confere e-mail e senha e devolve o token JWT.
    Task<TokenDto> LoginAsync(LoginDto dto);

    // Cadastra um usuário novo com o perfil "Comum".
    Task<UsuarioDto> RegistrarAsync(RegistroDto dto);

    // Busca os dados do usuário pelo Id (usado no endpoint "quem sou eu").
    Task<UsuarioDto> BuscarUsuarioAsync(int id);
}
