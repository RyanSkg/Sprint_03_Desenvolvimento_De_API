// Importa DateTime.
using System;

// Define a entidade Usuario, que vira a tabela "Usuarios" no banco e é usada no login.
public class Usuario
{
    // Guarda o identificador do usuário; o banco gera o número sozinho.
    public int Id { get; set; }

    // Guarda o nome do usuário.
    public string Nome { get; set; } = string.Empty;

    // Guarda o e-mail, que é usado como login; não pode repetir.
    public string Email { get; set; } = string.Empty;

    // Guarda a senha criptografada (hash); a senha original nunca é salva.
    public string SenhaHash { get; set; } = string.Empty;

    // Guarda o perfil do usuário ("Administrador" ou "Comum"), usado na autorização.
    public string Perfil { get; set; } = Perfis.Comum;

    // Guarda a data e hora em que o usuário foi cadastrado.
    public DateTime DataDeCadastro { get; set; }
}
