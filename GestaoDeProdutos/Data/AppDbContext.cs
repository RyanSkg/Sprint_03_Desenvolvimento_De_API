// Importa DbContext, DbSet, ModelBuilder e DeleteBehavior do Entity Framework Core.
using Microsoft.EntityFrameworkCore;

// Define o "contexto" do banco: a classe que liga as entidades do C# às tabelas do SQL Server.
public class AppDbContext : DbContext
{
    // Método construtor: recebe as opções (string de conexão, provedor...) configuradas no Program.cs.
    public AppDbContext(DbContextOptions<AppDbContext> opcoes) : base(opcoes)
    {
    }

    // Representa a tabela de categorias.
    public DbSet<Categoria> Categorias => Set<Categoria>();

    // Representa a tabela de produtos.
    public DbSet<Produto> Produtos => Set<Produto>();

    // Representa a tabela de usuários.
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    // Configura as tabelas, colunas e relacionamentos (Fluent API); roda quando o EF monta o modelo.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Mantém as configurações padrão do EF Core.
        base.OnModelCreating(modelBuilder);

        // Configura a tabela de categorias.
        modelBuilder.Entity<Categoria>(entidade =>
        {
            // Define o nome da tabela.
            entidade.ToTable("Categorias");

            // Define a chave primária.
            entidade.HasKey(categoria => categoria.Id);

            // Nome obrigatório com até 100 caracteres.
            entidade.Property(categoria => categoria.Nome).IsRequired().HasMaxLength(100);

            // Descrição opcional com até 300 caracteres.
            entidade.Property(categoria => categoria.Descricao).HasMaxLength(300);

            // Cria um índice único para o banco não aceitar duas categorias com o mesmo nome.
            entidade.HasIndex(categoria => categoria.Nome).IsUnique();
        });

        // Configura a tabela de produtos.
        modelBuilder.Entity<Produto>(entidade =>
        {
            // Define o nome da tabela.
            entidade.ToTable("Produtos");

            // Define a chave primária.
            entidade.HasKey(produto => produto.Id);

            // Nome obrigatório com até 120 caracteres.
            entidade.Property(produto => produto.Nome).IsRequired().HasMaxLength(120);

            // Descrição opcional com até 500 caracteres.
            entidade.Property(produto => produto.Descricao).HasMaxLength(500);

            // Preço com 18 dígitos no total e 2 depois da vírgula, ou seja, decimal(18,2) no SQL Server.
            entidade.Property(produto => produto.Preco).HasPrecision(18, 2);

            // Relacionamento 1:N: uma categoria tem muitos produtos e cada produto tem uma categoria.
            entidade.HasOne(produto => produto.Categoria)
                .WithMany(categoria => categoria.Produtos)
                .HasForeignKey(produto => produto.CategoriaId)
                // Restrict: o banco não deixa apagar uma categoria que ainda tem produtos.
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configura a tabela de usuários.
        modelBuilder.Entity<Usuario>(entidade =>
        {
            // Define o nome da tabela.
            entidade.ToTable("Usuarios");

            // Define a chave primária.
            entidade.HasKey(usuario => usuario.Id);

            // Nome obrigatório com até 100 caracteres.
            entidade.Property(usuario => usuario.Nome).IsRequired().HasMaxLength(100);

            // E-mail obrigatório com até 150 caracteres.
            entidade.Property(usuario => usuario.Email).IsRequired().HasMaxLength(150);

            // Cria um índice único para o banco não aceitar dois usuários com o mesmo e-mail.
            entidade.HasIndex(usuario => usuario.Email).IsUnique();

            // Hash da senha obrigatório.
            entidade.Property(usuario => usuario.SenhaHash).IsRequired();

            // Perfil obrigatório com até 20 caracteres.
            entidade.Property(usuario => usuario.Perfil).IsRequired().HasMaxLength(20);
        });
    }
}
