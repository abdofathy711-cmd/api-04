namespace JwtProductsApi.Models;

// Data sent when a user logs in.
public class LoginDto
{
    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
