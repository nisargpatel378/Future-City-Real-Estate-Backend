namespace RealEstate.Application.DTOs;

public record LoginDto(string Email, string Password);
public record RegisterDto(string Name, string Email, string Password, string? Phone);
public record AuthResponseDto(string Token, string Name, string Email, string Role, int Id);
public record ForgotPasswordDto(string Email);
public record ResetPasswordDto(string Token, string NewPassword);
public record ChangePasswordDto(string CurrentPassword, string NewPassword);

public class UserDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Role { get; set; } = "";
    public bool IsActive { get; set; }
    public string? Phone { get; set; }
    public string? ProfileImage { get; set; }
    public DateTime CreatedDate { get; set; }
}

public class UpdateProfileDto
{
    public string Name { get; set; } = "";
    public string? Phone { get; set; }
}
