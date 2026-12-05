// Importa ArgumentException e DateTime.
using System;

// Importa List.
using System.Collections.Generic;

// Importa Task, usado nos métodos assíncronos.
using System.Threading.Tasks;

// Implementa as regras de negócio das contas.
public class ContaService : IContaService
{
    // Define o número da primeira conta aberta (igual à Sprint 1).
    private const int PrimeiroNumeroDeConta = 1001;

    // Guarda o repositório de contas.
    private readonly IContaRepository repositorio;

    // Guarda o repositório de usuários, usado para buscar o gerente responsável.
    private readonly IUsuarioRepository usuarioRepositorio;

    // Método construtor: o ASP.NET Core entrega os repositórios (injeção de dependência).
    public ContaService(IContaRepository repositorio, IUsuarioRepository usuarioRepositorio)
    {
        // Guarda o repositório de contas.
        this.repositorio = repositorio;

        // Guarda o repositório de usuários.
        this.usuarioRepositorio = usuarioRepositorio;
    }

    // Lista as contas já convertidas para DTO.
    public async Task<List<ContaResponseDto>> ListarAsync(string? busca, string? tipo)
    {
        // Busca as contas no banco.
        List<Conta> contas = await repositorio.ListarAsync(busca, tipo);

        // Cria a lista que vai ser devolvida.
        List<ContaResponseDto> resposta = new List<ContaResponseDto>();

        // Percorre cada conta encontrada.
        foreach (Conta conta in contas)
        {
            // Converte a conta para DTO e coloca na lista.
            resposta.Add(ConverterParaDto(conta));
        }

        // Devolve a lista convertida.
        return resposta;
    }

    // Abre uma conta nova, tendo como gerente responsável o usuário informado.
    public async Task<ContaResponseDto> AbrirAsync(ContaRequestDto dto, int gerenteId)
    {
        // Confere a regra do limite de empréstimo.
        ValidarLimite(dto);

        // Busca o gerente (o usuário logado que está abrindo a conta).
        Usuario? gerente = await usuarioRepositorio.BuscarPorIdAsync(gerenteId);

        // Verifica se o gerente não existe (ex.: usuário apagado depois de gerar o token).
        if (gerente == null)
        {
            // Lança um erro avisando que o gerente não foi encontrado.
            throw new RecursoNaoEncontradoException($"O gerente de Id {gerenteId} não foi encontrado!");
        }

        // Gera o número da conta nova.
        int numeroConta = await GerarNumeroDaContaAsync();

        // Cria a entidade com os dados do DTO.
        Conta conta = new Conta
        {
            NumeroConta = numeroConta,
            Titular = dto.Titular.Trim(),
            Tipo = dto.Tipo,
            Saldo = dto.Saldo,
            LimiteDeEmprestimo = dto.LimiteDeEmprestimo,
            DataDeAbertura = DateTime.Now,
            GerenteId = gerente.Id,
            Gerente = gerente
        };

        // Salva no banco.
        await repositorio.AdicionarAsync(conta);

        // Devolve a conta criada (já com Id).
        return ConverterParaDto(conta);
    }

    // Altera uma conta.
    public async Task<ContaResponseDto> AtualizarAsync(int id, ContaRequestDto dto)
    {
        // Busca a conta, lançando erro se não existir.
        Conta conta = await BuscarOuFalharAsync(id);

        // Confere a regra do limite de empréstimo.
        ValidarLimite(dto);

        // Troca o titular.
        conta.Titular = dto.Titular.Trim();

        // Troca o tipo.
        conta.Tipo = dto.Tipo;

        // Troca o saldo.
        conta.Saldo = dto.Saldo;

        // Troca o limite de empréstimo.
        conta.LimiteDeEmprestimo = dto.LimiteDeEmprestimo;

        // Salva no banco.
        await repositorio.AtualizarAsync(conta);

        // Devolve a conta alterada.
        return ConverterParaDto(conta);
    }

    // Encerra (exclui) uma conta.
    public async Task EncerrarAsync(int id)
    {
        // Busca a conta, lançando erro se não existir.
        Conta conta = await BuscarOuFalharAsync(id);

        // Verifica se ainda tem dinheiro na conta.
        if (conta.Saldo > 0)
        {
            // Lança um erro, porque o banco não pode apagar uma conta com dinheiro do cliente.
            throw new RegraDeNegocioException($"Não é possível encerrar a conta {conta.NumeroConta}: ela ainda tem saldo de {conta.Saldo:C}. Zere o saldo antes.");
        }

        // Exclui do banco.
        await repositorio.RemoverAsync(conta);
    }

    // Confere a regra do limite: só conta empresarial tem limite, e ela precisa ter um limite maior que zero.
    private static void ValidarLimite(ContaRequestDto dto)
    {
        // Verifica se é conta empresarial sem limite.
        if (dto.Tipo == TiposDeConta.Empresarial && dto.LimiteDeEmprestimo <= 0)
        {
            // Lança um erro avisando que o limite é obrigatório.
            throw new ArgumentException("O limite de empréstimo precisa ser maior que zero para conta empresarial.");
        }

        // Verifica se é conta corrente ou poupança com limite.
        if (dto.Tipo != TiposDeConta.Empresarial && dto.LimiteDeEmprestimo > 0)
        {
            // Lança um erro avisando que só a empresarial tem limite.
            throw new ArgumentException("Empréstimo só está disponível para conta empresarial. Deixe o limite em zero.");
        }
    }

    // Gera o número da próxima conta (o maior número + 1, ou 1001 se for a primeira).
    private async Task<int> GerarNumeroDaContaAsync()
    {
        // Busca o maior número já usado.
        int? maiorNumero = await repositorio.BuscarMaiorNumeroAsync();

        // Verifica se ainda não existe conta.
        if (maiorNumero == null)
        {
            // Devolve o primeiro número.
            return PrimeiroNumeroDeConta;
        }

        // Devolve o próximo número.
        return maiorNumero.Value + 1;
    }

    // Busca a conta e lança RecursoNaoEncontradoException se ela não existir.
    private async Task<Conta> BuscarOuFalharAsync(int id)
    {
        // Busca a conta no banco.
        Conta? conta = await repositorio.BuscarPorIdAsync(id);

        // Verifica se não encontrou.
        if (conta == null)
        {
            // Lança um erro avisando que a conta não existe.
            throw new RecursoNaoEncontradoException($"A conta de Id {id} não foi encontrada!");
        }

        // Devolve a conta encontrada.
        return conta;
    }

    // Converte a entidade para o DTO de resposta.
    private static ContaResponseDto ConverterParaDto(Conta conta)
    {
        // Pega o nome do gerente; se a navegação não veio carregada, deixa vazio.
        string gerenteNome = conta.Gerente != null ? conta.Gerente.Nome : string.Empty;

        // Cria o DTO copiando os dados da entidade.
        return new ContaResponseDto
        {
            Id = conta.Id,
            NumeroConta = conta.NumeroConta,
            Titular = conta.Titular,
            Tipo = conta.Tipo,
            Saldo = conta.Saldo,
            LimiteDeEmprestimo = conta.LimiteDeEmprestimo,
            DataDeAbertura = conta.DataDeAbertura,
            GerenteId = conta.GerenteId,
            GerenteNome = gerenteNome
        };
    }
}
