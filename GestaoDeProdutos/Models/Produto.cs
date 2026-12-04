// Importa DateTime.
using System;

// Define a entidade Produto, que vira a tabela "Produtos" no banco.
public class Produto
{
    // Guarda o identificador do produto; o banco gera o número sozinho.
    public int Id { get; set; }

    // Guarda o nome do produto.
    public string Nome { get; set; } = string.Empty;

    // Guarda uma descrição opcional do produto.
    public string? Descricao { get; set; }

    // Guarda o preço de venda do produto.
    public decimal Preco { get; set; }

    // Guarda quantas unidades existem no estoque.
    public int QuantidadeEmEstoque { get; set; }

    // Indica se o produto está ativo (disponível para venda).
    public bool Ativo { get; set; } = true;

    // Guarda a data e hora em que o produto foi cadastrado.
    public DateTime DataDeCadastro { get; set; }

    // Guarda o Id da categoria do produto (chave estrangeira).
    public int CategoriaId { get; set; }

    // Guarda a categoria do produto (propriedade de navegação do EF Core).
    public Categoria? Categoria { get; set; }
}
