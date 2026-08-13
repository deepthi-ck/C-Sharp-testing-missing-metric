using CSharpTesting.Domain.Exceptions;

namespace CSharpTesting.Application.Validators;

public static class TaskRequestValidator
{
    public static void ValidateTitle(string? title)
    {
        if (string.IsNullOrWhiteSpace(title) || title.Length > 200)
        {
            throw new DomainException("invalid title");
        }
    }

    public static void ValidatePriority(int priority)
    {
        if (priority is < 1 or > 5)
        {
            throw new DomainException("priority out of range");
        }
    }

    public static string SanitizeText(string? raw)
    {
        if (raw is null)
        {
            throw new DomainException("missing text");
        }

        var trimmed = raw.Trim();
        if (trimmed.Length is 0 or > 500 || trimmed.Contains('<') || trimmed.Contains('>'))
        {
            throw new DomainException("invalid text");
        }

        return trimmed;
    }
}
