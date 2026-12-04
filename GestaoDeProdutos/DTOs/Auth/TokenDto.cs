// Importa DateTime.
using System;

// Define o que a API devolve quando o login dá certo.
public class TokenDto
{
    // Token JWT que o cliente deve mandar no cabeçalho "Authorization: Bearer ...".
    public string Token { get; set; } = string.Empty;

    // Data e hora em que o token deixa de valer.
    public DateTime Expiracao { get; set; }

    // Dados do usuário que fez login.
    public UsuarioDto Usuario { get; set; } = new UsuarioDto();
}
