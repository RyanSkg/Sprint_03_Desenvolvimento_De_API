// Define os perfis de acesso do sistema em um só lugar, para não escrever o texto solto pelo código.
public static class Perfis
{
    // Perfil que pode cadastrar, alterar e excluir.
    public const string Administrador = "Administrador";

    // Perfil que só pode consultar.
    public const string Comum = "Comum";
}
