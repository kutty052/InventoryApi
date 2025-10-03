using System.ComponentModel.DataAnnotations;

namespace InventoryApi.Models
{
    public class Asset
    {
        public int Id { get; set; }
        [Required] public string Name { get; set; } = null!;
        public string? Category { get; set; }
        public string? Status { get; set; }
    }
}
