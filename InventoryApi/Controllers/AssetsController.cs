using InventoryApi.Data;
using InventoryApi.DTOs;
using InventoryApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AssetsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public AssetsController(ApplicationDbContext db) { _db = db; }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _db.Assets.ToListAsync();
            var dto = list.Select(a => new AssetDto(a.Id, a.Name, a.Category, a.Status));
            return Ok(dto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var asset = await _db.Assets.FindAsync(id);
            if (asset == null) return NotFound();
            return Ok(new AssetDto(asset.Id, asset.Name, asset.Category, asset.Status));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateAssetRequest req)
        {
            var asset = new Asset { Name = req.Name, Category = req.Category, Status = req.Status };
            _db.Assets.Add(asset);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = asset.Id }, new AssetDto(asset.Id, asset.Name, asset.Category, asset.Status));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateAssetRequest req)
        {
            var asset = await _db.Assets.FindAsync(id);
            if (asset == null) return NotFound();
            asset.Name = req.Name; asset.Category = req.Category; asset.Status = req.Status;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var asset = await _db.Assets.FindAsync(id);
            if (asset == null) return NotFound();
            _db.Assets.Remove(asset);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
