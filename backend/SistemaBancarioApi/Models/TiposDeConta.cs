// Define os tipos de conta do banco em um só lugar, para não escrever o texto solto pelo código.
public static class TiposDeConta
{
    // Conta corrente.
    public const string Corrente = "Corrente";

    // Conta poupança.
    public const string Poupanca = "Poupança";

    // Conta empresarial (a única que tem limite de empréstimo).
    public const string Empresarial = "Empresarial";

    // Lista com todos os tipos aceitos.
    public static readonly string[] Todos = { Corrente, Poupanca, Empresarial };
}
