namespace Finex.Infrastructure.Security;

public sealed class HmacReplayNonce
{
    public byte[] NonceHash { get; set; } = [];
    public DateTime ExpiresAtUtc { get; set; }
}