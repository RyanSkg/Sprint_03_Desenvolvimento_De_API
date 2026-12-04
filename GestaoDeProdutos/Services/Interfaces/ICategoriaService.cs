// Importa List.
using System.Collections.Generic;

// Importa Task, usado nos métodos assíncronos.
using System.Threading.Tasks;

// Define o "contrato" das regras de negócio de categorias; o controller só conhece esta interface.
public interface ICategoriaService
{
    // Lista todas as categorias.
    Task<List<CategoriaResponseDto>> ListarAsync();

    // Busca uma categoria pelo Id.
    Task<CategoriaResponseDto> BuscarPorIdAsync(int id);

    // Cadastra uma categoria.
    Task<CategoriaResponseDto> CriarAsync(CategoriaRequestDto dto);

    // Altera uma categoria.
    Task<CategoriaResponseDto> AtualizarAsync(int id, CategoriaRequestDto dto);

    // Exclui uma categoria.
    Task RemoverAsync(int id);
}
