// Importa List.
using System.Collections.Generic;

// Importa IQueryable, Where, OrderBy e Select, usados para montar a consulta.
using System.Linq;

// Importa Task, usado nos métodos assíncronos.
using System.Threading.Tasks;

// Importa Include, ToListAsync, FirstOrDefaultAsync e MaxAsync do Entity Framework Core.
using Microsoft.EntityFrameworkCore;

// Implementa o acesso ao banco para contas usando o Entity Framework Core.
public class ContaRepository : IContaRepository
{
    // Guarda o contexto do banco.
    private readonly AppDbContext contexto;

    // Método construtor: o ASP.NET Core entrega o contexto (injeção de dependência).
    public ContaRepository(AppDbContext contexto)
    {
        // Guarda o contexto recebido.
        this.contexto = contexto;
    }

    // Busca as contas, podendo filtrar por titular/número e por tipo.
    public async Task<List<Conta>> ListarAsync(string? busca, string? tipo)
    {
        // Começa a consulta com todas as contas, trazendo o gerente junto (JOIN).
        IQueryable<Conta> consulta = contexto.Contas.Include(conta => conta.Gerente);

        // Verifica se foi informado um texto de busca.
        if (!string.IsNullOrWhiteSpace(busca))
        {
            // Tira os espaços sobrando do texto digitado.
            string texto = busca.Trim();

            // Verifica se o texto é um número, para procurar também pelo número da conta.
            if (int.TryParse(texto, out int numero))
            {
                // Filtra pelo número da conta ou pelo titular.
                consulta = consulta.Where(conta => conta.NumeroConta == numero || conta.Titular.Contains(texto));
            }
            else
            {
                // Filtra os titulares que contêm o texto (vira um LIKE no SQL Server).
                consulta = consulta.Where(conta => conta.Titular.Contains(texto));
            }
        }

        // Verifica se foi informado um tipo.
        if (!string.IsNullOrWhiteSpace(tipo))
        {
            // Filtra as contas do tipo informado.
            consulta = consulta.Where(conta => conta.Tipo == tipo);
        }

        // Ordena pelo número da conta e executa a consulta no banco.
        return await consulta.OrderBy(conta => conta.NumeroConta).ToListAsync();
    }

    // Busca uma conta pelo Id.
    public async Task<Conta?> BuscarPorIdAsync(int id)
    {
        // Devolve a primeira conta com o Id informado (já com o gerente), ou null.
        return await contexto.Contas
            .Include(conta => conta.Gerente)
            .FirstOrDefaultAsync(conta => conta.Id == id);
    }

    // Devolve o maior número de conta cadastrado.
    public async Task<int?> BuscarMaiorNumeroAsync()
    {
        // O "(int?)" faz o MAX devolver null quando a tabela está vazia, em vez de dar erro.
        return await contexto.Contas.MaxAsync(conta => (int?)conta.NumeroConta);
    }

    // Cadastra uma conta nova.
    public async Task AdicionarAsync(Conta conta)
    {
        // Coloca a conta no contexto (ainda não foi para o banco).
        contexto.Contas.Add(conta);

        // Envia o INSERT para o banco; depois disso a conta já tem Id.
        await contexto.SaveChangesAsync();
    }

    // Salva as alterações feitas em uma conta.
    public async Task AtualizarAsync(Conta conta)
    {
        // Marca a conta como alterada.
        contexto.Contas.Update(conta);

        // Envia o UPDATE para o banco.
        await contexto.SaveChangesAsync();
    }

    // Exclui uma conta.
    public async Task RemoverAsync(Conta conta)
    {
        // Marca a conta para exclusão.
        contexto.Contas.Remove(conta);

        // Envia o DELETE para o banco.
        await contexto.SaveChangesAsync();
    }
}
