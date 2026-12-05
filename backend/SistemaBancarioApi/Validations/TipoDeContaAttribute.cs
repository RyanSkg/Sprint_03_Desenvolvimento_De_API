// Importa ValidationAttribute e ValidationResult, usados para criar validações próprias.
using System.ComponentModel.DataAnnotations;

// Validação customizada: só aceita os tipos de conta que o banco trabalha.
public class TipoDeContaAttribute : ValidationAttribute
{
    // Método chamado pelo ASP.NET Core para validar o valor do campo.
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        // Converte o valor recebido para texto.
        string? tipo = value as string;

        // Verifica se o campo veio vazio; quem cuida de campo obrigatório é o [Required].
        if (string.IsNullOrEmpty(tipo))
        {
            // Considera válido.
            return ValidationResult.Success;
        }

        // Percorre cada tipo aceito.
        foreach (string tipoAceito in TiposDeConta.Todos)
        {
            // Verifica se o tipo recebido é um dos aceitos.
            if (tipo == tipoAceito)
            {
                // Se for, o valor é válido.
                return ValidationResult.Success;
            }
        }

        // Se o laço terminou sem encontrar, retorna o erro listando os tipos aceitos.
        return new ValidationResult($"Tipo de conta inválido. Use: {string.Join(", ", TiposDeConta.Todos)}.");
    }
}
