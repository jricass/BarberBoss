using System.Text.RegularExpressions;
using FluentValidation;
using FluentValidation.Validators;

namespace BarberBoss.Application.UseCases.Users;

public partial class PasswordValidator<T> : PropertyValidator<T, string>
{
    public override string Name => "PasswordValidator";
    public const string ERROR_MESSAGE_KEY = "ErrorMessage";
    public const string INVALID_PASSWORD = "Sua senha deve ter no mínimo 8 caracteres, contento pelo menos uma letra maiúscula, uma minúscula, um número e um caractere especial (!, ?, *, ., @)";

    protected override string GetDefaultMessageTemplate(string errorCode)
    {
        return $"{{{ERROR_MESSAGE_KEY}}}";
    }

    public override bool IsValid(ValidationContext<T> context, string password)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            context.MessageFormatter.AppendArgument(ERROR_MESSAGE_KEY, INVALID_PASSWORD);
            return false;
        }

        if (password.Length < 8)
        {
            context.MessageFormatter.AppendArgument(ERROR_MESSAGE_KEY, INVALID_PASSWORD);
            return false;
        }

        if (!Regex.IsMatch(password, @"[A-Z]+"))
        {
            context.MessageFormatter.AppendArgument(ERROR_MESSAGE_KEY, INVALID_PASSWORD);
            return false;
        }

        if (!Regex.IsMatch(password, @"[a-z]+"))
        {
            context.MessageFormatter.AppendArgument(ERROR_MESSAGE_KEY, INVALID_PASSWORD);
            return false;
        }

        if (!Regex.IsMatch(password, @"[0-9]+"))
        {
            context.MessageFormatter.AppendArgument(ERROR_MESSAGE_KEY, INVALID_PASSWORD);
            return false;
        }

        if (!SpecialCaracters().IsMatch(password))
        {
            context.MessageFormatter.AppendArgument(ERROR_MESSAGE_KEY, INVALID_PASSWORD);
            return false;
        }

        return true;
    }

    [GeneratedRegex(@"[\!\?\*\.\@]+")]
    private static partial Regex SpecialCaracters();
}