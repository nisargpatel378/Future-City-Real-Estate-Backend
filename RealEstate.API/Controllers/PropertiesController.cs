using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate.Application.DTOs;
using RealEstate.Application.Interfaces;

namespace RealEstate.API.Controllers;

[ApiController] [Route("api/[controller]")]
public class PropertiesController(IPropertyService props) : ControllerBase
{
    private int? UserId => User.Identity?.IsAuthenticated == true ? int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!) : null;
    [HttpPost("search")] public async Task<IActionResult> Search(PropertySearchDto dto) => Ok(await props.SearchAsync(dto, UserId));
    [HttpGet("featured")] public async Task<IActionResult> Featured() => Ok(await props.GetFeaturedAsync(UserId));
    [HttpGet("latest")] public async Task<IActionResult> Latest([FromQuery] int count = 8) => Ok(await props.GetLatestAsync(count, UserId));
    [HttpGet("slug/{slug}")] public async Task<IActionResult> GetBySlug(string slug) { var r = await props.GetBySlugAsync(slug, UserId); if (r != null) await props.RecordViewAsync(r.Id, HttpContext.Connection.RemoteIpAddress?.ToString()); return r == null ? NotFound() : Ok(r); }
    [HttpGet("{id}")] public async Task<IActionResult> Get(int id) => await props.GetByIdAsync(id, UserId) is var r && r != null ? Ok(r) : NotFound();
    [Authorize(Roles="Admin")] [HttpPost] public async Task<IActionResult> Create(CreatePropertyDto dto) => Ok(await props.CreateAsync(dto));
    [Authorize(Roles="Admin")] [HttpPut("{id}")] public async Task<IActionResult> Update(int id, UpdatePropertyDto dto) => await props.UpdateAsync(id, dto) is var r && r != null ? Ok(r) : NotFound();
    [Authorize(Roles="Admin")] [HttpDelete("{id}")] public async Task<IActionResult> Delete(int id) => Ok(await props.DeleteAsync(id));
    [Authorize(Roles="Admin")] [HttpPatch("{id}/toggle-status")] public async Task<IActionResult> ToggleStatus(int id) => Ok(await props.ToggleStatusAsync(id));
    [Authorize(Roles="Admin")] [HttpPatch("{id}/toggle-featured")] public async Task<IActionResult> ToggleFeatured(int id) => Ok(await props.ToggleFeaturedAsync(id));
    [Authorize(Roles="Admin")] [HttpPost("{id}/images")] public async Task<IActionResult> AddImage(int id, IFormFile file) { var path = await SaveFile(file); return Ok(await props.AddImageAsync(id, path)); }
    [Authorize(Roles="Admin")] [HttpDelete("images/{imageId}")] public async Task<IActionResult> DeleteImage(int imageId) => Ok(await props.DeleteImageAsync(imageId));
    [Authorize(Roles="Admin")] [HttpPatch("images/{imageId}/thumbnail")] public async Task<IActionResult> SetThumb(int imageId) => Ok(await props.SetThumbnailAsync(imageId));
    [Authorize(Roles="Admin")] [HttpPost("{id}/images/reorder")] public async Task<IActionResult> Reorder(int id, [FromBody] List<int> ids) => Ok(await props.ReorderImagesAsync(ids));
    private async Task<string> SaveFile(IFormFile uploadedFile) { var upload = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads"); Directory.CreateDirectory(upload); var name = $"{Guid.NewGuid()}{Path.GetExtension(uploadedFile.FileName)}"; using var s = System.IO.File.Create(Path.Combine(upload, name)); await uploadedFile.CopyToAsync(s); return $"/uploads/{name}"; }
}
