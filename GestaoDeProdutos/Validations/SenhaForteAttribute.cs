// Importa ValidationAttribute e ValidationResult, usados para criar validações próprias.
using System.ComponentModel.DataAnnotations;

// Validação customizada: exige que a senha tenha pelo menos uma letra e um número.
public class SenhaForteAttribute : ValidationAttribute
{
    // Método chamado pelo ASP.NET Core para validar o valor do campo.
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        // Converte o valor recebido para texto.
        string? senha = value as string;

        // Verifica se o campo veio vazio; quem cuida de campo obrigatório é o [Required].
        if (string.IsNullOrEmpty(senha))
        {
            // Considera válido.
            return ValidationResult.Success;
        }

        // Começa supondo que a senha não tem letra.
        bool temLetra = false;

        // Começa supondo que a senha não tem número.
        bool temNumero = false;

        // Percorre cada caractere da senha.
        foreach (char caractere in senha)
        {
            // Verifica se o caractere é uma letra.
            if (char.IsLetter(caractere))
            {
                // Marca que encontrou uma letra.
                temLetra = true;
            }

            // Verifica se o caractere é um número.
            if (char.IsDigit(caractere))
            {
                // Marca que encontrou um número.
                temNumero = true;
            }
        }

        // Verifica se faltou letra ou número.
        if (!temLetra || !temNumero)
        {
            // Retorna o erro explicando a regra.
            return new ValidationResult("A senha precisa ter pelo menos uma letra e um número.");
        }

        // Se chegou aqui, a senha é válida.
        return ValidationResult.Success;
    }
}
