// Importa DateTime.
using System;

// Define os dados da conta que a API devolve para o cliente.
public class ContaResponseDto
{
    // Identificador interno da conta (usado nas rotas PUT e DELETE).
    public int Id { get; set; }

    // Número da conta.
    public int NumeroConta { get; set; }

    // Nome do titular.
    public string Titular { get; set; } = string.Empty;

    // Tipo da conta.
    public string Tipo { get; set; } = string.Empty;

    // Saldo da conta.
    public decimal Saldo { get; set; }

    // Limite de empréstimo (zero quando não é empresarial).
    public decimal LimiteDeEmprestimo { get; set; }

    // Data e hora da abertura.
    public DateTime DataDeAbertura { get; set; }

    // Id do gerente responsável pela conta.
    public int GerenteId { get; set; }

    // Nome do gerente responsável, para o front-end não precisar buscar o usuário separado.
    public string GerenteNome { get; set; } = string.Empty;
}
