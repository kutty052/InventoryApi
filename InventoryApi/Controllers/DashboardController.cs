using InventoryApi.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public DashboardController(ApplicationDbContext db) { _db = db; }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var totalAssets = await _db.Assets.CountAsync();
            var totalUsers = await _db.Users.CountAsync();
            return Ok(new { totalAssets, totalUsers, maintenanceDue = 0, faultsReported = 0 });
        }
    }
}
