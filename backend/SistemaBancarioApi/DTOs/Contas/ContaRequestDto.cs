// Importa Required, StringLength, Range e as outras validações prontas.
using System.ComponentModel.DataAnnotations;

// Define os dados que o cliente envia para abrir ou alterar uma conta (POST e PUT).
public class ContaRequestDto
{
    // Nome do titular: obrigatório, de 3 a 100 caracteres.
    [Required(ErrorMessage = "O nome do titular é obrigatório.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "O nome do titular deve ter entre 3 e 100 caracteres.")]
    public string Titular { get; set; } = string.Empty;

    // Tipo da conta: obrigatório e precisa ser Corrente, Poupança ou Empresarial (validação customizada).
    [Required(ErrorMessage = "O tipo da conta é obrigatório.")]
    [TipoDeConta]
    public string Tipo { get; set; } = string.Empty;

    // Saldo: não pode ser negativo e tem no máximo 2 casas decimais (validação customizada).
    [Range(0, 1000000000.0, ErrorMessage = "O saldo não pode ser negativo.")]
    [CasasDecimais(2)]
    public decimal Saldo { get; set; }

    // Limite de empréstimo: obrigatório só para conta empresarial (a regra fica no service).
    [Range(0, 10000000.0, ErrorMessage = "O limite de empréstimo deve estar entre R$ 0,00 e R$ 10.000.000,00.")]
    [CasasDecimais(2)]
    [Display(Name = "LimiteDeEmprestimo")]
    public decimal LimiteDeEmprestimo { get; set; }
}
