using Newtonsoft.Json;
using Twitch.EventSub.Messages.NotificationMessage.Events.ChannelShared;

namespace Twitch.EventSub.Messages.NotificationMessage.Events.ChannelHype
{
    public class ChannelHypeTrainEndEvent : WebSocketNotificationEvent
    {
        [JsonProperty("broadcaster_user_id")]
        public string BroadcasterUserId { get; set; }

        [JsonProperty("broadcaster_user_login")]
        public string BroadcasterUserLogin { get; set; }

        [JsonProperty("broadcaster_user_name")]
        public string BroadcasterUserName { get; set; }
        
        [JsonProperty("ended_at")]
        public string EndedAt { get; set; }

        [JsonProperty("cooldown_ends_at")]
        public string CooldownEndsAt { get; set; }

        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("total")]
        public int Total { get; set; }

        [JsonProperty("progress")]
        public int Progress { get; set; }

        [JsonProperty("goal")]
        public int Goal { get; set; }

        [JsonProperty("top_contributions")]
        public List<TopContribution> TopContributions { get; set; }

        [JsonProperty("level")]
        public int Level { get; set; }

        [JsonProperty("shared_train_participants")]
        public List<Participant>? SharedTrainParticipants { get; set; }

        [JsonProperty("started_at")]
        public string StartedAt { get; set; }

        [JsonProperty("expires_at")]
        public string ExpiresAt { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; } // treasure | golden_kappa | mythic | regular

        [JsonProperty("is_shared_train")]
        public bool IsSharedTrain { get; set; }
    }
}