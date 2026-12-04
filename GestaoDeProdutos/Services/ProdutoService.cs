// Importa DateTime.
using System;

// Importa List.
using System.Collections.Generic;

// Importa Task, usado nos métodos assíncronos.
using System.Threading.Tasks;

// Implementa as regras de negócio de produtos.
public class ProdutoService : IProdutoService
{
    // Guarda o repositório de produtos.
    private readonly IProdutoRepository produtoRepositorio;

    // Guarda o repositório de categorias, usado para conferir se a categoria existe.
    private readonly ICategoriaRepository categoriaRepositorio;

    // Método construtor: o ASP.NET Core entrega os repositórios (injeção de dependência).
    public ProdutoService(IProdutoRepository produtoRepositorio, ICategoriaRepository categoriaRepositorio)
    {
        // Guarda o repositório de produtos.
        this.produtoRepositorio = produtoRepositorio;

        // Guarda o repositório de categorias.
        this.categoriaRepositorio = categoriaRepositorio;
    }

    // Lista os produtos já convertidos para DTO.
    public async Task<List<ProdutoResponseDto>> ListarAsync(string? busca, int? categoriaId)
    {
        // Busca os produtos no banco.
        List<Produto> produtos = await produtoRepositorio.ListarAsync(busca, categoriaId);

        // Cria a lista que vai ser devolvida.
        List<ProdutoResponseDto> resposta = new List<ProdutoResponseDto>();

        // Percorre cada produto encontrado.
        foreach (Produto produto in produtos)
        {
            // Converte o produto para DTO e coloca na lista.
            resposta.Add(ConverterParaDto(produto));
        }

        // Devolve a lista convertida.
        return resposta;
    }

    // Busca um produto pelo Id.
    public async Task<ProdutoResponseDto> BuscarPorIdAsync(int id)
    {
        // Busca o produto, lançando erro se não existir.
        Produto produto = await BuscarOuFalharAsync(id);

        // Devolve o produto convertido.
        return ConverterParaDto(produto);
    }

    // Cadastra um produto.
    public async Task<ProdutoResponseDto> CriarAsync(ProdutoRequestDto dto)
    {
        // Tira os espaços sobrando do nome.
        string nome = dto.Nome.Trim();

        // Verifica se o nome já está em uso (0 = nenhum produto ignorado).
        if (await produtoRepositorio.ExisteComNomeAsync(nome, 0))
        {
            // Lança um erro avisando que o nome repetiu.
            throw new RegraDeNegocioException($"Já existe um produto com o nome \"{nome}\".");
        }

        // Busca a categoria, lançando erro se ela não existir.
        Categoria categoria = await BuscarCategoriaOuFalharAsync(dto.CategoriaId);

        // Cria a entidade com os dados do DTO.
        Produto produto = new Produto
        {
            Nome = nome,
            Descricao = LimparTexto(dto.Descricao),
            Preco = dto.Preco,
            QuantidadeEmEstoque = dto.QuantidadeEmEstoque,
            Ativo = dto.Ativo,
            DataDeCadastro = DateTime.Now,
            CategoriaId = categoria.Id,
            Categoria = categoria
        };

        // Salva no banco.
        await produtoRepositorio.AdicionarAsync(produto);

        // Devolve o produto criado (já com Id).
        return ConverterParaDto(produto);
    }

    // Altera um produto.
    public async Task<ProdutoResponseDto> AtualizarAsync(int id, ProdutoRequestDto dto)
    {
        // Busca o produto, lançando erro se não existir.
        Produto produto = await BuscarOuFalharAsync(id);

        // Tira os espaços sobrando do nome.
        string nome = dto.Nome.Trim();

        // Verifica se outro produto já usa esse nome.
        if (await produtoRepositorio.ExisteComNomeAsync(nome, id))
        {
            // Lança um erro avisando que o nome repetiu.
            throw new RegraDeNegocioException($"Já existe um produto com o nome \"{nome}\".");
        }

        // Busca a categoria nova, lançando erro se ela não existir.
        Categoria categoria = await BuscarCategoriaOuFalharAsync(dto.CategoriaId);

        // Troca o nome.
        produto.Nome = nome;

        // Troca a descrição.
        produto.Descricao = LimparTexto(dto.Descricao);

        // Troca o preço.
        produto.Preco = dto.Preco;

        // Troca a quantidade em estoque.
        produto.QuantidadeEmEstoque = dto.QuantidadeEmEstoque;

        // Troca a situação (ativo ou inativo).
        produto.Ativo = dto.Ativo;

        // Troca o Id da categoria.
        produto.CategoriaId = categoria.Id;

        // Troca a categoria (mantém a navegação certa para montar a resposta).
        produto.Categoria = categoria;

        // Salva no banco.
        await produtoRepositorio.AtualizarAsync(produto);

        // Devolve o produto alterado.
        return ConverterParaDto(produto);
    }

    // Exclui um produto.
    public async Task RemoverAsync(int id)
    {
        // Busca o produto, lançando erro se não existir.
        Produto produto = await BuscarOuFalharAsync(id);

        // Exclui do banco.
        await produtoRepositorio.RemoverAsync(produto);
    }

    // Busca o produto e lança RecursoNaoEncontradoException se ele não existir.
    private async Task<Produto> BuscarOuFalharAsync(int id)
    {
        // Busca o produto no banco.
        Produto? produto = await produtoRepositorio.BuscarPorIdAsync(id);

        // Verifica se não encontrou.
        if (produto == null)
        {
            // Lança um erro avisando que o produto não existe.
            throw new RecursoNaoEncontradoException($"O produto {id} não foi encontrado.");
        }

        // Devolve o produto encontrado.
        return produto;
    }

    // Busca a categoria e lança RecursoNaoEncontradoException se ela não existir.
    private async Task<Categoria> BuscarCategoriaOuFalharAsync(int categoriaId)
    {
        // Busca a categoria no banco.
        Categoria? categoria = await categoriaRepositorio.BuscarPorIdAsync(categoriaId);

        // Verifica se não encontrou.
        if (categoria == null)
        {
            // Lança um erro avisando que a categoria não existe.
            throw new RecursoNaoEncontradoException($"A categoria {categoriaId} não foi encontrada.");
        }

        // Devolve a categoria encontrada.
        return categoria;
    }

    // Converte a entidade para o DTO de resposta.
    private static ProdutoResponseDto ConverterParaDto(Produto produto)
    {
        // Pega o nome da categoria; se a navegação não veio carregada, deixa vazio.
        string categoriaNome = produto.Categoria != null ? produto.Categoria.Nome : string.Empty;

        // Cria o DTO copiando os dados da entidade.
        return new ProdutoResponseDto
        {
            Id = produto.Id,
            Nome = produto.Nome,
            Descricao = produto.Descricao,
            Preco = produto.Preco,
            QuantidadeEmEstoque = produto.QuantidadeEmEstoque,
            Ativo = produto.Ativo,
            DataDeCadastro = produto.DataDeCadastro,
            CategoriaId = produto.CategoriaId,
            CategoriaNome = categoriaNome
        };
    }

    // Transforma texto vazio em null e tira os espaços sobrando.
    private static string? LimparTexto(string? texto)
    {
        // Verifica se o texto veio vazio.
        if (string.IsNullOrWhiteSpace(texto))
        {
            // Devolve null para o banco guardar como vazio.
            return null;
        }

        // Devolve o texto sem espaços sobrando.
        return texto.Trim();
    }
}
