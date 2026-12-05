// Importa List.
using System.Collections.Generic;

// Importa Task, usado nos métodos assíncronos.
using System.Threading.Tasks;

// Define o "contrato" de acesso ao banco para contas; o service só conhece esta interface.
public interface IContaRepository
{
    // Busca as contas, podendo filtrar por titular/número e por tipo.
    Task<List<Conta>> ListarAsync(string? busca, string? tipo);

    // Busca uma conta pelo Id; devolve null se não existir.
    Task<Conta?> BuscarPorIdAsync(int id);

    // Devolve o maior número de conta cadastrado; devolve null se ainda não existir conta.
    Task<int?> BuscarMaiorNumeroAsync();

    // Cadastra uma conta nova.
    Task AdicionarAsync(Conta conta);

    // Salva as alterações feitas em uma conta.
    Task AtualizarAsync(Conta conta);

    // Exclui uma conta.
    Task RemoverAsync(Conta conta);
}
