namespace CSharpTesting.Application.Services;

public static class SafeLogger
{
    private static readonly HashSet<string> Blocked = new(StringComparer.OrdinalIgnoreCase)
    {
        "email", "ssn", "password", "pan", "dob", "secret", "token", "apikey"
    };

    public static void Info(string eventName, IReadOnlyDictionary<string, object> fields)
    {
        var parts = new List<string> { eventName };
        foreach (var pair in fields)
        {
            var key = pair.Key.Replace("_", string.Empty);
            if (Blocked.Contains(key) || Blocked.Contains(pair.Key))
            {
                continue;
            }

            parts.Add(pair.Key + "=" + pair.Value);
        }

        Console.WriteLine(string.Join(' ', parts));
    }
}
