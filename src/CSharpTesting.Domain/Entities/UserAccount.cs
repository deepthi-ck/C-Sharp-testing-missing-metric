namespace CSharpTesting.Domain.Entities;

public sealed class UserAccount
{
    public long Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public Enums.Role Role { get; set; } = Enums.Role.Member;
    public bool Active { get; set; } = true;
}
