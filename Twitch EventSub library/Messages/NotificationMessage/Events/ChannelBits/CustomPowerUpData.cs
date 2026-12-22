using Newtonsoft.Json;

namespace Twitch.EventSub.Messages.NotificationMessage.Events.ChannelBits;

public sealed class CustomPowerUpData
{
    [JsonProperty("title")]
    public string Title { get; init; } = null!;

    [JsonProperty("reward_id")]
    public string RewardId { get; init; } = null!;
}