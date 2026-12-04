// Importa List, usada para guardar os produtos da categoria.
using System.Collections.Generic;

// Define a entidade Categoria, que vira a tabela "Categorias" no banco.
public class Categoria
{
    // Guarda o identificador da categoria; o banco gera o número sozinho.
    public int Id { get; set; }

    // Guarda o nome da categoria (ex.: "Eletrônicos").
    public string Nome { get; set; } = string.Empty;

    // Guarda uma descrição opcional da categoria.
    public string? Descricao { get; set; }

    // Guarda os produtos que pertencem a esta categoria (lado "muitos" do relacionamento 1:N).
    public List<Produto> Produtos { get; set; } = new List<Produto>();
}
