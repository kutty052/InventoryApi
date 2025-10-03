namespace InventoryApi.DTOs
{
    public record AssetDto(int Id, string Name, string? Category, string? Status);
    public record CreateAssetRequest(string Name, string? Category, string? Status);
}
