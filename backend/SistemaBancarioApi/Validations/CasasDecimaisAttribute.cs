// Importa Math e Decimal.
using System;

// Importa ValidationAttribute e ValidationResult, usados para criar validações próprias.
using System.ComponentModel.DataAnnotations;

// Validação customizada: não deixa um valor decimal ter mais casas depois da vírgula do que o permitido.
// Exemplo de uso: [CasasDecimais(2)] em cima do preço impede valores como 10,999.
public class CasasDecimaisAttribute : ValidationAttribute
{
    // Guarda quantas casas decimais são permitidas.
    public int Maximo { get; }

    // Método construtor: recebe o máximo de casas decimais.
    public CasasDecimaisAttribute(int maximo)
    {
        // Guarda o máximo recebido.
        Maximo = maximo;
    }

    // Método chamado pelo ASP.NET Core para validar o valor do campo.
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        // Verifica se o campo veio vazio; quem cuida de campo obrigatório é o [Required].
        if (value == null)
        {
            // Considera válido.
            return ValidationResult.Success;
        }

        // Converte o valor recebido para decimal.
        decimal numero = Convert.ToDecimal(value);

        // Arredonda o número para o máximo de casas permitido.
        decimal arredondado = Math.Round(numero, Maximo);

        // Verifica se o número muda ao ser arredondado, o que indica casas a mais.
        if (numero != arredondado)
        {
            // Retorna o erro com o nome do campo.
            return new ValidationResult($"O campo {validationContext.DisplayName} pode ter no máximo {Maximo} casas decimais.");
        }

        // Se chegou aqui, o valor é válido.
        return ValidationResult.Success;
    }
}
