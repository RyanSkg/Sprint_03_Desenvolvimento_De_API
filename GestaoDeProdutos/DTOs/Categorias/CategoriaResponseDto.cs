// Define os dados da categoria que a API devolve para o cliente.
public class CategoriaResponseDto
{
    // Identificador da categoria.
    public int Id { get; set; }

    // Nome da categoria.
    public string Nome { get; set; } = string.Empty;

    // Descrição da categoria.
    public string? Descricao { get; set; }

    // Quantos produtos estão cadastrados nesta categoria.
    public int QuantidadeDeProdutos { get; set; }
}
