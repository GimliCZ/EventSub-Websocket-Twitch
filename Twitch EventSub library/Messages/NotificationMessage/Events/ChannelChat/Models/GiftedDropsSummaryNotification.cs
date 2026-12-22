using Newtonsoft.Json;

namespace Twitch.EventSub.Messages.NotificationMessage.Events.ChannelChat.Models;

public sealed class GiftedDropsSummaryNotification
{
    [JsonProperty("recipient_count")]
    public int RecipientCount { get; init; }
}