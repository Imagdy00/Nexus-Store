namespace Nexus.API.Dtos;

public class UserDto
{
    public string Email { get; set; } = null!;
    public string DisplayName { get; set; } = null!;
    public string Token { get; set; } = null!; // دي أهم حتة
}