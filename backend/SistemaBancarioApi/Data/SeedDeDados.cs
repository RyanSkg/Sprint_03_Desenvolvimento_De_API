// Importa DateTime.
using System;

// Importa Task, usado nos métodos assíncronos.
using System.Threading.Tasks;

// Importa PasswordHasher, usado para criptografar as senhas iniciais.
using Microsoft.AspNetCore.Identity;

// Importa MigrateAsync, AnyAsync e FirstAsync do Entity Framework Core.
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
            // Cadastra o gerente, que pode abrir, alterar e encerrar contas.
            contexto.Usuarios.Add(CriarUsuario("Carlos Mendes", "admin@banco.com", "Admin123", Perfis.Administrador));

            // Cadastra um usuário comum, que só pode consultar (para testar o controle de acesso).
            contexto.Usuarios.Add(CriarUsuario("Juliana Rocha", "usuario@banco.com", "Usuario123", Perfis.Comum));
        }

        // Salva os usuários, para o gerente já ter Id quando as contas forem criadas.
        await contexto.SaveChangesAsync();

        // Verifica se ainda não existe nenhuma conta.
        if (!await contexto.Contas.AnyAsync())
        {
            // Busca o gerente (administrador) que vai ser o responsável pelas contas iniciais.
            Usuario gerente = await contexto.Usuarios.FirstAsync(usuario => usuario.Perfil == Perfis.Administrador);

            // Abre uma conta de cada tipo para o sistema não começar vazio (as mesmas da Sprint 1).
            contexto.Contas.Add(CriarConta(1001, "Ana Souza", TiposDeConta.Corrente, 1500m, 0m, gerente.Id));
            contexto.Contas.Add(CriarConta(1002, "Bruno Lima", TiposDeConta.Poupanca, 3000m, 0m, gerente.Id));
            contexto.Contas.Add(CriarConta(1003, "Padaria Pão Quente", TiposDeConta.Empresarial, 8000m, 20000m, gerente.Id));

            // Salva as contas no banco.
            await contexto.SaveChangesAsync();
        }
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

    // Monta uma conta com os dados recebidos.
    private static Conta CriarConta(int numeroConta, string titular, string tipo, decimal saldo, decimal limiteDeEmprestimo, int gerenteId)
    {
        // Cria e devolve a conta.
        return new Conta
        {
            NumeroConta = numeroConta,
            Titular = titular,
            Tipo = tipo,
            Saldo = saldo,
            LimiteDeEmprestimo = limiteDeEmprestimo,
            DataDeAbertura = DateTime.Now,
            GerenteId = gerenteId
        };
    }
}
