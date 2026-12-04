// Importa Required, StringLength, Range e as outras validações prontas.
using System.ComponentModel.DataAnnotations;

// Define os dados que o cliente envia para cadastrar ou alterar um produto (POST e PUT).
public class ProdutoRequestDto
{
    // Nome do produto: obrigatório, de 2 a 120 caracteres.
    [Required(ErrorMessage = "O nome do produto é obrigatório.")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "O nome do produto deve ter entre 2 e 120 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    // Descrição do produto: opcional, até 500 caracteres.
    [StringLength(500, ErrorMessage = "A descrição do produto pode ter no máximo 500 caracteres.")]
    public string? Descricao { get; set; }

    // Preço: maior que zero e com no máximo 2 casas decimais (validação customizada).
    [Range(0.01, 1000000.0, ErrorMessage = "O preço deve estar entre R$ 0,01 e R$ 1.000.000,00.")]
    [CasasDecimais(2)]
    [Display(Name = "Preço")]
    public decimal Preco { get; set; }

    // Quantidade em estoque: não pode ser negativa.
    [Range(0, 100000, ErrorMessage = "A quantidade em estoque deve estar entre 0 e 100.000.")]
    public int QuantidadeEmEstoque { get; set; }

    // Indica se o produto está ativo; se não for enviado, começa ativo.
    public bool Ativo { get; set; } = true;

    // Categoria do produto: precisa ser um Id válido (maior que zero).
    [Range(1, int.MaxValue, ErrorMessage = "Informe uma categoria válida.")]
    public int CategoriaId { get; set; }
}
