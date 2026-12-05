// Importa List.
using System.Collections.Generic;

// Importa Task, usado nos métodos assíncronos.
using System.Threading.Tasks;

// Define o "contrato" das regras de negócio de contas; o controller só conhece esta interface.
public interface IContaService
{
    // Lista as contas, podendo filtrar por titular/número e por tipo.
    Task<List<ContaResponseDto>> ListarAsync(string? busca, string? tipo);

    // Abre uma conta nova, tendo como gerente responsável o usuário informado.
    Task<ContaResponseDto> AbrirAsync(ContaRequestDto dto, int gerenteId);

    // Altera uma conta.
    Task<ContaResponseDto> AtualizarAsync(int id, ContaRequestDto dto);

    // Encerra (exclui) uma conta.
    Task EncerrarAsync(int id);
}
