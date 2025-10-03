namespace InventoryApi.DTOs
{
    public record LoginRequest(string Username, string Password);
    public record LoginResponse(string Token, object User);
    public record RegisterRequest(string Username, string Password);
}
