namespace Jahesh.SmartWallet.Application.Models;

public readonly struct TrackingIdDto(string trackingId)
{
    public string TrackingId { get; } = trackingId;
}