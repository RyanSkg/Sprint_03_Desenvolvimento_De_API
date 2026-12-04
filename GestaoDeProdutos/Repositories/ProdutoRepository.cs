// Importa List.
using System.Collections.Generic;

// Importa IQueryable, Where e OrderBy, usados para montar a consulta.
using System.Linq;

// Importa Task, usado nos métodos assíncronos.
using System.Threading.Tasks;

// Importa Include, ToListAsync, FirstOrDefaultAsync e AnyAsync do Entity Framework Core.
using Microsoft.EntityFrameworkCore;

// Implementa o acesso ao banco para produtos usando o Entity Framework Core.
public class ProdutoRepository : IProdutoRepository
{
    // Guarda o contexto do banco.
    private readonly AppDbContext contexto;

    // Método construtor: o ASP.NET Core entrega o contexto (injeção de dependência).
    public ProdutoRepository(AppDbContext contexto)
    {
        // Guarda o contexto recebido.
        this.contexto = contexto;
    }

    // Busca os produtos, podendo filtrar por parte do nome e pela categoria.
    public async Task<List<Produto>> ListarAsync(string? busca, int? categoriaId)
    {
        // Começa a consulta trazendo a categoria junto (JOIN).
        IQueryable<Produto> consulta = contexto.Produtos.Include(produto => produto.Categoria);

        // Verifica se foi informado um texto de busca.
        if (!string.IsNullOrWhiteSpace(busca))
        {
            // Tira os espaços sobrando do texto digitado.
            string texto = busca.Trim();

            // Filtra os produtos cujo nome contém o texto (vira um LIKE no SQL Server).
            consulta = consulta.Where(produto => produto.Nome.Contains(texto));
        }

        // Verifica se foi informada uma categoria.
        if (categoriaId.HasValue)
        {
            // Filtra os produtos da categoria informada.
            consulta = consulta.Where(produto => produto.CategoriaId == categoriaId.Value);
        }

        // Ordena pelo nome e executa a consulta no banco.
        return await consulta.OrderBy(produto => produto.Nome).ToListAsync();
    }

    // Busca um produto pelo Id, já com a categoria.
    public async Task<Produto?> BuscarPorIdAsync(int id)
    {
        // Devolve o primeiro produto com o Id informado, ou null.
        return await contexto.Produtos
            .Include(produto => produto.Categoria)
            .FirstOrDefaultAsync(produto => produto.Id == id);
    }

    // Verifica se já existe outro produto com o mesmo nome.
    public async Task<bool> ExisteComNomeAsync(string nome, int idIgnorado)
    {
        // Procura um nome igual em um produto que não seja o que está sendo alterado.
        return await contexto.Produtos
            .AnyAsync(produto => produto.Nome == nome && produto.Id != idIgnorado);
    }

    // Cadastra um produto novo.
    public async Task AdicionarAsync(Produto produto)
    {
        // Coloca o produto no contexto (ainda não foi para o banco).
        contexto.Produtos.Add(produto);

        // Envia o INSERT para o banco; depois disso o produto já tem Id.
        await contexto.SaveChangesAsync();
    }

    // Salva as alterações feitas em um produto.
    public async Task AtualizarAsync(Produto produto)
    {
        // Marca o produto como alterado.
        contexto.Produtos.Update(produto);

        // Envia o UPDATE para o banco.
        await contexto.SaveChangesAsync();
    }

    // Exclui um produto.
    public async Task RemoverAsync(Produto produto)
    {
        // Marca o produto para exclusão.
        contexto.Produtos.Remove(produto);

        // Envia o DELETE para o banco.
        await contexto.SaveChangesAsync();
    }
}
