// Importa Required, EmailAddress, StringLength e as outras validações prontas.
using System.ComponentModel.DataAnnotations;

// Define os dados que o cliente envia para criar uma conta nova.
public class RegistroDto
{
    // Nome do usuário: obrigatório, de 3 a 100 caracteres.
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    // E-mail do usuário: obrigatório, em formato válido e com até 150 caracteres.
    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    [StringLength(150, ErrorMessage = "O e-mail pode ter no máximo 150 caracteres.")]
    public string Email { get; set; } = string.Empty;

    // Senha: obrigatória, de 6 a 50 caracteres, com letra e número (validação customizada).
    [Required(ErrorMessage = "A senha é obrigatória.")]
    [StringLength(50, MinimumLength = 6, ErrorMessage = "A senha deve ter entre 6 e 50 caracteres.")]
    [SenhaForte]
    public string Senha { get; set; } = string.Empty;
}
