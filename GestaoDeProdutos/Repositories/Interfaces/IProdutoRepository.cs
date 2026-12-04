// Importa List.
using System.Collections.Generic;

// Importa Task, usado nos métodos assíncronos.
using System.Threading.Tasks;

// Define o "contrato" de acesso ao banco para produtos; o service só conhece esta interface.
public interface IProdutoRepository
{
    // Busca os produtos, podendo filtrar por parte do nome e pela categoria.
    Task<List<Produto>> ListarAsync(string? busca, int? categoriaId);

    // Busca um produto pelo Id, já com a categoria; devolve null se não existir.
    Task<Produto?> BuscarPorIdAsync(int id);

    // Verifica se já existe outro produto com o mesmo nome (ignorando o Id informado).
    Task<bool> ExisteComNomeAsync(string nome, int idIgnorado);

    // Cadastra um produto novo.
    Task AdicionarAsync(Produto produto);

    // Salva as alterações feitas em um produto.
    Task AtualizarAsync(Produto produto);

    // Exclui um produto.
    Task RemoverAsync(Produto produto);
}
