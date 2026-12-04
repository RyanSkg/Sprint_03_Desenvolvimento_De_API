// Importa List.
using System.Collections.Generic;

// Importa OrderBy, usado para ordenar a consulta.
using System.Linq;

// Importa Task, usado nos métodos assíncronos.
using System.Threading.Tasks;

// Importa Include, ToListAsync, FirstOrDefaultAsync e AnyAsync do Entity Framework Core.
using Microsoft.EntityFrameworkCore;

// Implementa o acesso ao banco para categorias usando o Entity Framework Core.
public class CategoriaRepository : ICategoriaRepository
{
    // Guarda o contexto do banco.
    private readonly AppDbContext contexto;

    // Método construtor: o ASP.NET Core entrega o contexto (injeção de dependência).
    public CategoriaRepository(AppDbContext contexto)
    {
        // Guarda o contexto recebido.
        this.contexto = contexto;
    }

    // Busca todas as categorias em ordem alfabética, já com os produtos de cada uma.
    public async Task<List<Categoria>> ListarAsync()
    {
        // O EF transforma esta consulta em um SELECT com JOIN e ORDER BY no SQL Server.
        return await contexto.Categorias
            .Include(categoria => categoria.Produtos)
            .OrderBy(categoria => categoria.Nome)
            .ToListAsync();
    }

    // Busca uma categoria pelo Id, já com os produtos.
    public async Task<Categoria?> BuscarPorIdAsync(int id)
    {
        // Devolve a primeira categoria com o Id informado, ou null.
        return await contexto.Categorias
            .Include(categoria => categoria.Produtos)
            .FirstOrDefaultAsync(categoria => categoria.Id == id);
    }

    // Verifica se já existe outra categoria com o mesmo nome.
    public async Task<bool> ExisteComNomeAsync(string nome, int idIgnorado)
    {
        // Procura um nome igual em uma categoria que não seja a que está sendo alterada.
        return await contexto.Categorias
            .AnyAsync(categoria => categoria.Nome == nome && categoria.Id != idIgnorado);
    }

    // Verifica se existe algum produto ligado à categoria.
    public async Task<bool> PossuiProdutosAsync(int id)
    {
        // Procura um produto com o CategoriaId informado.
        return await contexto.Produtos.AnyAsync(produto => produto.CategoriaId == id);
    }

    // Cadastra uma categoria nova.
    public async Task AdicionarAsync(Categoria categoria)
    {
        // Coloca a categoria no contexto (ainda não foi para o banco).
        contexto.Categorias.Add(categoria);

        // Envia o INSERT para o banco; depois disso a categoria já tem Id.
        await contexto.SaveChangesAsync();
    }

    // Salva as alterações feitas em uma categoria.
    public async Task AtualizarAsync(Categoria categoria)
    {
        // Marca a categoria como alterada.
        contexto.Categorias.Update(categoria);

        // Envia o UPDATE para o banco.
        await contexto.SaveChangesAsync();
    }

    // Exclui uma categoria.
    public async Task RemoverAsync(Categoria categoria)
    {
        // Marca a categoria para exclusão.
        contexto.Categorias.Remove(categoria);

        // Envia o DELETE para o banco.
        await contexto.SaveChangesAsync();
    }
}
