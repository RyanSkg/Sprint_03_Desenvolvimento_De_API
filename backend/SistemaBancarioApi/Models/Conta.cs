// Importa DateTime.
using System;

// Define a entidade Conta, que vira a tabela "Contas" no banco.
public class Conta
{
    // Guarda o identificador interno da conta; o banco gera o número sozinho.
    public int Id { get; set; }

    // Guarda o número da conta que aparece para o cliente (começa em 1001, como na Sprint 1).
    public int NumeroConta { get; set; }

    // Guarda o nome do titular da conta.
    public string Titular { get; set; } = string.Empty;

    // Guarda o tipo da conta ("Corrente", "Poupança" ou "Empresarial").
    public string Tipo { get; set; } = TiposDeConta.Corrente;

    // Guarda o saldo da conta.
    public decimal Saldo { get; set; }

    // Guarda o limite de empréstimo; só a conta empresarial tem limite.
    public decimal LimiteDeEmprestimo { get; set; }

    // Guarda a data e hora em que a conta foi aberta.
    public DateTime DataDeAbertura { get; set; }

    // Guarda o Id do gerente responsável pela conta (chave estrangeira para a tabela Usuarios).
    public int GerenteId { get; set; }

    // Guarda o gerente responsável pela conta (propriedade de navegação do EF Core).
    public Usuario? Gerente { get; set; }
}
