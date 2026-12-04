// Importa List.
using System.Collections.Generic;

// Importa Task, usado nos métodos assíncronos.
using System.Threading.Tasks;

// Define o "contrato" das regras de negócio de produtos; o controller só conhece esta interface.
public interface IProdutoService
{
    // Lista os produtos, podendo filtrar por nome e categoria.
    Task<List<ProdutoResponseDto>> ListarAsync(string? busca, int? categoriaId);

    // Busca um produto pelo Id.
    Task<ProdutoResponseDto> BuscarPorIdAsync(int id);

    // Cadastra um produto.
    Task<ProdutoResponseDto> CriarAsync(ProdutoRequestDto dto);

    // Altera um produto.
    Task<ProdutoResponseDto> AtualizarAsync(int id, ProdutoRequestDto dto);

    // Exclui um produto.
    Task RemoverAsync(int id);
}
