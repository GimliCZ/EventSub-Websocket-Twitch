using Newtonsoft.Json;

namespace Twitch.EventSub.Messages.NotificationMessage.Events.ChannelChat.Models;

public sealed class WatchStreakNotification
{
    [JsonProperty("streak_count")]
    public int StreakCount { get; init; }

    [JsonProperty("channel_points_awarded")]
    public int ChannelPointsAwarded { get; init; }
}