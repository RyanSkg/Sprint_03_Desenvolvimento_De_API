// Importa Required, StringLength e as outras validações prontas.
using System.ComponentModel.DataAnnotations;

// Define os dados que o cliente envia para cadastrar ou alterar uma categoria (POST e PUT).
public class CategoriaRequestDto
{
    // Nome da categoria: obrigatório, de 2 a 100 caracteres.
    [Required(ErrorMessage = "O nome da categoria é obrigatório.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "O nome da categoria deve ter entre 2 e 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    // Descrição da categoria: opcional, até 300 caracteres.
    [StringLength(300, ErrorMessage = "A descrição da categoria pode ter no máximo 300 caracteres.")]
    public string? Descricao { get; set; }
}
