// Importa List.
using System.Collections.Generic;

// Importa Task, usado nos métodos assíncronos.
using System.Threading.Tasks;

// Define o "contrato" de acesso ao banco para categorias; o service só conhece esta interface.
public interface ICategoriaRepository
{
    // Busca todas as categorias, já com os produtos de cada uma.
    Task<List<Categoria>> ListarAsync();

    // Busca uma categoria pelo Id; devolve null se não existir.
    Task<Categoria?> BuscarPorIdAsync(int id);

    // Verifica se já existe outra categoria com o mesmo nome (ignorando o Id informado).
    Task<bool> ExisteComNomeAsync(string nome, int idIgnorado);

    // Verifica se a categoria tem algum produto ligado a ela.
    Task<bool> PossuiProdutosAsync(int id);

    // Cadastra uma categoria nova.
    Task AdicionarAsync(Categoria categoria);

    // Salva as alterações feitas em uma categoria.
    Task AtualizarAsync(Categoria categoria);

    // Exclui uma categoria.
    Task RemoverAsync(Categoria categoria);
}
