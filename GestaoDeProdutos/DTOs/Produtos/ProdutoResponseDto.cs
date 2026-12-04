// Importa DateTime.
using System;

// Define os dados do produto que a API devolve para o cliente.
public class ProdutoResponseDto
{
    // Identificador do produto.
    public int Id { get; set; }

    // Nome do produto.
    public string Nome { get; set; } = string.Empty;

    // Descrição do produto.
    public string? Descricao { get; set; }

    // Preço do produto.
    public decimal Preco { get; set; }

    // Quantidade em estoque.
    public int QuantidadeEmEstoque { get; set; }

    // Indica se o produto está ativo.
    public bool Ativo { get; set; }

    // Data e hora do cadastro.
    public DateTime DataDeCadastro { get; set; }

    // Id da categoria do produto.
    public int CategoriaId { get; set; }

    // Nome da categoria, para o front-end não precisar buscar a categoria separado.
    public string CategoriaNome { get; set; } = string.Empty;
}
