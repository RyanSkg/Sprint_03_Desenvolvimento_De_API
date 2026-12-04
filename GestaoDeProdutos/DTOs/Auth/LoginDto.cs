// Importa Required, EmailAddress e as outras validações prontas.
using System.ComponentModel.DataAnnotations;

// Define os dados que o cliente envia para fazer login.
public class LoginDto
{
    // E-mail do usuário: obrigatório e em formato válido.
    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    public string Email { get; set; } = string.Empty;

    // Senha do usuário: obrigatória.
    [Required(ErrorMessage = "A senha é obrigatória.")]
    public string Senha { get; set; } = string.Empty;
}
