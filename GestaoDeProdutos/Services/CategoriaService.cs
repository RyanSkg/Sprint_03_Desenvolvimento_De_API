// Importa List.
using System.Collections.Generic;

// Importa Task, usado nos métodos assíncronos.
using System.Threading.Tasks;

// Implementa as regras de negócio de categorias.
public class CategoriaService : ICategoriaService
{
    // Guarda o repositório de categorias.
    private readonly ICategoriaRepository repositorio;

    // Método construtor: o ASP.NET Core entrega o repositório (injeção de dependência).
    public CategoriaService(ICategoriaRepository repositorio)
    {
        // Guarda o repositório recebido.
        this.repositorio = repositorio;
    }

    // Lista todas as categorias já convertidas para DTO.
    public async Task<List<CategoriaResponseDto>> ListarAsync()
    {
        // Busca as categorias no banco.
        List<Categoria> categorias = await repositorio.ListarAsync();

        // Cria a lista que vai ser devolvida.
        List<CategoriaResponseDto> resposta = new List<CategoriaResponseDto>();

        // Percorre cada categoria encontrada.
        foreach (Categoria categoria in categorias)
        {
            // Converte a categoria para DTO e coloca na lista.
            resposta.Add(ConverterParaDto(categoria));
        }

        // Devolve a lista convertida.
        return resposta;
    }

    // Busca uma categoria pelo Id.
    public async Task<CategoriaResponseDto> BuscarPorIdAsync(int id)
    {
        // Busca a categoria, lançando erro se não existir.
        Categoria categoria = await BuscarOuFalharAsync(id);

        // Devolve a categoria convertida.
        return ConverterParaDto(categoria);
    }

    // Cadastra uma categoria.
    public async Task<CategoriaResponseDto> CriarAsync(CategoriaRequestDto dto)
    {
        // Tira os espaços sobrando do nome.
        string nome = dto.Nome.Trim();

        // Verifica se o nome já está em uso (0 = nenhuma categoria ignorada).
        if (await repositorio.ExisteComNomeAsync(nome, 0))
        {
            // Lança um erro avisando que o nome repetiu.
            throw new RegraDeNegocioException($"Já existe uma categoria com o nome \"{nome}\".");
        }

        // Cria a entidade com os dados do DTO.
        Categoria categoria = new Categoria { Nome = nome, Descricao = LimparTexto(dto.Descricao) };

        // Salva no banco.
        await repositorio.AdicionarAsync(categoria);

        // Devolve a categoria criada (já com Id).
        return ConverterParaDto(categoria);
    }

    // Altera uma categoria.
    public async Task<CategoriaResponseDto> AtualizarAsync(int id, CategoriaRequestDto dto)
    {
        // Busca a categoria, lançando erro se não existir.
        Categoria categoria = await BuscarOuFalharAsync(id);

        // Tira os espaços sobrando do nome.
        string nome = dto.Nome.Trim();

        // Verifica se outra categoria já usa esse nome.
        if (await repositorio.ExisteComNomeAsync(nome, id))
        {
            // Lança um erro avisando que o nome repetiu.
            throw new RegraDeNegocioException($"Já existe uma categoria com o nome \"{nome}\".");
        }

        // Troca o nome.
        categoria.Nome = nome;

        // Troca a descrição.
        categoria.Descricao = LimparTexto(dto.Descricao);

        // Salva no banco.
        await repositorio.AtualizarAsync(categoria);

        // Devolve a categoria alterada.
        return ConverterParaDto(categoria);
    }

    // Exclui uma categoria.
    public async Task RemoverAsync(int id)
    {
        // Busca a categoria, lançando erro se não existir.
        Categoria categoria = await BuscarOuFalharAsync(id);

        // Verifica se ainda existem produtos nessa categoria.
        if (await repositorio.PossuiProdutosAsync(id))
        {
            // Lança um erro, porque apagar a categoria deixaria produtos sem categoria.
            throw new RegraDeNegocioException("Não é possível excluir uma categoria que ainda possui produtos.");
        }

        // Exclui do banco.
        await repositorio.RemoverAsync(categoria);
    }

    // Busca a categoria e lança RecursoNaoEncontradoException se ela não existir.
    private async Task<Categoria> BuscarOuFalharAsync(int id)
    {
        // Busca a categoria no banco.
        Categoria? categoria = await repositorio.BuscarPorIdAsync(id);

        // Verifica se não encontrou.
        if (categoria == null)
        {
            // Lança um erro avisando que a categoria não existe.
            throw new RecursoNaoEncontradoException($"A categoria {id} não foi encontrada.");
        }

        // Devolve a categoria encontrada.
        return categoria;
    }

    // Converte a entidade para o DTO de resposta.
    private static CategoriaResponseDto ConverterParaDto(Categoria categoria)
    {
        // Cria o DTO copiando os dados da entidade.
        return new CategoriaResponseDto
        {
            Id = categoria.Id,
            Nome = categoria.Nome,
            Descricao = categoria.Descricao,
            QuantidadeDeProdutos = categoria.Produtos.Count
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
