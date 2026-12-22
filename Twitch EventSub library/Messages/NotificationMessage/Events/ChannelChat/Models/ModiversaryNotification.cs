using Newtonsoft.Json;

namespace Twitch.EventSub.Messages.NotificationMessage.Events.ChannelChat.Models;

public sealed class ModiversaryNotification
{
    [JsonProperty("months")]
    public int Months { get; init; }
}