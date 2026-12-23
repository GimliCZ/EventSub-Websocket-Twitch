using Newtonsoft.Json;

namespace Twitch.EventSub.Messages.NotificationMessage.Events.ChannelBits;

public class ChannelCustomPowerUpRedemptionAddEvent : WebSocketNotificationEvent
{
    [JsonProperty("id")]
    public string Id { get; init; } = null!;

    [JsonProperty("broadcaster_user_id")]
    public string BroadcasterUserId { get; init; } = null!;

    [JsonProperty("broadcaster_user_login")]
    public string BroadcasterUserLogin { get; init; } = null!;

    [JsonProperty("broadcaster_user_name")]
    public string BroadcasterUserName { get; init; } = null!;

    [JsonProperty("user_id")]
    public string UserId { get; init; } = null!;

    [JsonProperty("user_login")]
    public string UserLogin { get; init; } = null!;

    [JsonProperty("user_name")]
    public string UserName { get; init; } = null!;

    [JsonProperty("user_input")]
    public string UserInput { get; init; } = null!; // empty string if not provided

    [JsonProperty("status")]
    public string Status { get; init; } = null!; // "fulfilled"

    [JsonProperty("custom_power_up")]
    public CustomPowerUp CustomPowerUp { get; init; } = null!;

    [JsonProperty("redeemed_at")]
    public DateTimeOffset RedeemedAt { get; init; }
}