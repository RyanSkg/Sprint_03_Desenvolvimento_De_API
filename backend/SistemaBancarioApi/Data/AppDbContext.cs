// Importa DbContext, DbSet, ModelBuilder e DeleteBehavior do Entity Framework Core.
using Microsoft.EntityFrameworkCore;

// Define o "contexto" do banco: a classe que liga as entidades do C# às tabelas do SQL Server.
public class AppDbContext : DbContext
{
    // Método construtor: recebe as opções (string de conexão, provedor...) configuradas no Program.cs.
    public AppDbContext(DbContextOptions<AppDbContext> opcoes) : base(opcoes)
    {
    }

    // Representa a tabela de contas.
    public DbSet<Conta> Contas => Set<Conta>();

    // Representa a tabela de usuários.
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    // Configura as tabelas e colunas (Fluent API); roda quando o EF monta o modelo.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Mantém as configurações padrão do EF Core.
        base.OnModelCreating(modelBuilder);

        // Configura a tabela de contas.
        modelBuilder.Entity<Conta>(entidade =>
        {
            // Define o nome da tabela.
            entidade.ToTable("Contas");

            // Define a chave primária.
            entidade.HasKey(conta => conta.Id);

            // Cria um índice único para o banco não aceitar dois números de conta iguais.
            entidade.HasIndex(conta => conta.NumeroConta).IsUnique();

            // Titular obrigatório com até 100 caracteres.
            entidade.Property(conta => conta.Titular).IsRequired().HasMaxLength(100);

            // Tipo obrigatório com até 20 caracteres.
            entidade.Property(conta => conta.Tipo).IsRequired().HasMaxLength(20);

            // Saldo com 18 dígitos no total e 2 depois da vírgula, ou seja, decimal(18,2) no SQL Server.
            entidade.Property(conta => conta.Saldo).HasPrecision(18, 2);

            // Limite de empréstimo também em decimal(18,2).
            entidade.Property(conta => conta.LimiteDeEmprestimo).HasPrecision(18, 2);

            // Relacionamento 1:N: um gerente (usuário) é responsável por muitas contas e cada conta tem um gerente.
            entidade.HasOne(conta => conta.Gerente)
                .WithMany(usuario => usuario.Contas)
                .HasForeignKey(conta => conta.GerenteId)
                // Restrict: o banco não deixa apagar um usuário que ainda é gerente de alguma conta.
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
