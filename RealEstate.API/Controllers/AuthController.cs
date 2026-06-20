using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate.Application.DTOs;
using RealEstate.Application.Interfaces;

namespace RealEstate.API.Controllers;

[ApiController] [Route("api/[controller]")]
public class AuthController(IAuthService auth) : ControllerBase
{
    [HttpPost("login")] public async Task<IActionResult> Login(LoginDto dto) { var r = await auth.LoginAsync(dto); return r == null ? Unauthorized("Invalid credentials") : Ok(r); }
    [HttpPost("register")] public async Task<IActionResult> Register(RegisterDto dto) { var r = await auth.RegisterAsync(dto); return r == null ? BadRequest("Email already exists") : Ok(r); }
    [HttpPost("forgot-password")] public async Task<IActionResult> ForgotPassword(ForgotPasswordDto dto) { var r = await auth.ForgotPasswordAsync(dto.Email); return Ok(new { success = r, message = r ? "Reset token generated" : "Email not found" }); }
    [HttpPost("reset-password")] public async Task<IActionResult> ResetPassword(ResetPasswordDto dto) { var r = await auth.ResetPasswordAsync(dto); return r ? Ok("Password reset successful") : BadRequest("Invalid or expired token"); }
    [Authorize] [HttpPost("change-password")] public async Task<IActionResult> ChangePassword(ChangePasswordDto dto) { var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!); var r = await auth.ChangePasswordAsync(userId, dto); return r ? Ok("Password changed") : BadRequest("Current password incorrect"); }
    [Authorize] [HttpGet("me")] public IActionResult Me() => Ok(new { id = User.FindFirstValue(ClaimTypes.NameIdentifier), name = User.FindFirstValue(ClaimTypes.Name), email = User.FindFirstValue(ClaimTypes.Email), role = User.FindFirstValue(ClaimTypes.Role) });
}
