using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate.Application.DTOs;
using RealEstate.Application.Interfaces;

namespace RealEstate.API.Controllers;

[ApiController] [Route("api/[controller]")] [Authorize]
public class UsersController(IUserService users) : ControllerBase
{
    [Authorize(Roles="Admin")] [HttpGet] public async Task<IActionResult> GetAll() => Ok(await users.GetAllAsync());
    [HttpGet("{id}")] public async Task<IActionResult> Get(int id) => Ok(await users.GetByIdAsync(id));
    [HttpPut("profile")] public async Task<IActionResult> UpdateProfile(UpdateProfileDto dto) { var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!); var r = await users.UpdateProfileAsync(userId, dto); return r == null ? NotFound() : Ok(r); }
    [Authorize(Roles="Admin")] [HttpPatch("{id}/toggle-status")] public async Task<IActionResult> ToggleStatus(int id) => Ok(await users.ToggleUserStatusAsync(id));
    [Authorize(Roles="Admin")] [HttpDelete("{id}")] public async Task<IActionResult> Delete(int id) => Ok(await users.DeleteAsync(id));
}
