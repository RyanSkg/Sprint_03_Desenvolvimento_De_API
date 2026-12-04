// Importa DateTime.
using System;

// Importa Task, usado nos métodos assíncronos.
using System.Threading.Tasks;

// Importa PasswordHasher, usado para criptografar as senhas iniciais.
using Microsoft.AspNetCore.Identity;

// Importa MigrateAsync e AnyAsync do Entity Framework Core.
using Microsoft.EntityFrameworkCore;

// Classe que prepara o banco quando a API sobe: aplica as migrations e cadastra os dados iniciais.
public static class SeedDeDados
{
    // Aplica as migrations pendentes e cadastra os dados iniciais, se o banco estiver vazio.
    public static async Task InicializarAsync(AppDbContext contexto)
    {
        // Cria o banco (se não existir) e aplica as migrations que ainda não foram aplicadas.
        await contexto.Database.MigrateAsync();

        // Verifica se ainda não existe nenhum usuário.
        if (!await contexto.Usuarios.AnyAsync())
        {
            // Cadastra o administrador padrão.
            contexto.Usuarios.Add(CriarUsuario("Administrador", "admin@produtos.com", "Admin123", Perfis.Administrador));

            // Cadastra um usuário comum, para testar o controle de acesso.
            contexto.Usuarios.Add(CriarUsuario("Usuário Comum", "usuario@produtos.com", "Usuario123", Perfis.Comum));
        }

        // Verifica se ainda não existe nenhuma categoria.
        if (!await contexto.Categorias.AnyAsync())
        {
            // Cria as categorias iniciais.
            Categoria eletronicos = new Categoria { Nome = "Eletrônicos", Descricao = "Celulares, notebooks e acessórios" };
            Categoria escritorio = new Categoria { Nome = "Escritório", Descricao = "Papelaria e móveis de escritório" };
            Categoria alimentos = new Categoria { Nome = "Alimentos", Descricao = "Itens de mercearia" };

            // Coloca as categorias no contexto.
            contexto.Categorias.Add(eletronicos);
            contexto.Categorias.Add(escritorio);
            contexto.Categorias.Add(alimentos);

            // Cadastra alguns produtos para a tabela não começar vazia.
            contexto.Produtos.Add(CriarProduto("Notebook Dell Inspiron 15", "16 GB de RAM, SSD de 512 GB", 4299.90m, 8, eletronicos));
            contexto.Produtos.Add(CriarProduto("Mouse sem fio Logitech", "Conexão USB e 12 meses de bateria", 89.90m, 35, eletronicos));
            contexto.Produtos.Add(CriarProduto("Cadeira de escritório", "Ergonômica, com regulagem de altura", 749.00m, 5, escritorio));
            contexto.Produtos.Add(CriarProduto("Caderno universitário", "10 matérias, 200 folhas", 24.50m, 120, escritorio));
            contexto.Produtos.Add(CriarProduto("Café torrado 500 g", "Torra média", 18.99m, 60, alimentos));
        }

        // Salva tudo de uma vez no banco.
        await contexto.SaveChangesAsync();
    }

    // Monta um usuário com a senha já criptografada.
    private static Usuario CriarUsuario(string nome, string email, string senha, string perfil)
    {
        // Cria o usuário com os dados recebidos.
        Usuario usuario = new Usuario { Nome = nome, Email = email, Perfil = perfil, DataDeCadastro = DateTime.Now };

        // Cria o objeto que gera o hash da senha (o mesmo usado pelo ASP.NET Core Identity).
        PasswordHasher<Usuario> hasher = new PasswordHasher<Usuario>();

        // Guarda só o hash; a senha original não fica salva.
        usuario.SenhaHash = hasher.HashPassword(usuario, senha);

        // Devolve o usuário montado.
        return usuario;
    }

    // Monta um produto ligado à categoria recebida.
    private static Produto CriarProduto(string nome, string descricao, decimal preco, int quantidade, Categoria categoria)
    {
        // Cria e devolve o produto com os dados recebidos.
        return new Produto
        {
            Nome = nome,
            Descricao = descricao,
            Preco = preco,
            QuantidadeEmEstoque = quantidade,
            Ativo = true,
            DataDeCadastro = DateTime.Now,
            Categoria = categoria
        };
    }
}
