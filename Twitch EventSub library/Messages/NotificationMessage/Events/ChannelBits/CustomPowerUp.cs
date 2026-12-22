using Newtonsoft.Json;

namespace Twitch.EventSub.Messages.NotificationMessage.Events.ChannelBits;

public sealed class CustomPowerUp
{
    [JsonProperty("id")]
    public string Id { get; init; } = null!;

    [JsonProperty("title")]
    public string Title { get; init; } = null!;

    [JsonProperty("bits")]
    public int Bits { get; init; }

    [JsonProperty("prompt")]
    public string Prompt { get; init; } = null!;
}