using Newtonsoft.Json;

namespace Twitch.EventSub.Messages.NotificationMessage.Events.ChannelChat.Models;

public sealed class Gif
{
    [JsonProperty("id")]
    public string Id { get; init; } = null!;

    [JsonProperty("url")]
    public string Url { get; init; } = null!; // must be used unmodified when rendering the GIF
}