namespace Twitch.EventSub.API.Enums
{
    public enum SubscriptionStatusTypes
    {
        Enabled,
        NotificationFailuresExceeded,
        AuthorizationRevoked,
        ModeratorRemoved,
        GuestStarModeratorRemoved,
        UserRemoved,
        ChatUserBanned,
        VersionRemoved,
        BetaMaintenance,
        WebsocketDisconnected,
        WebsocketFailedPingPong,
        WebsocketReceivedInboundTraffic,
        WebsocketConnectionUnused,
        WebsocketInternalError,
        WebsocketNetworkTimeout,
        WebsocketNetworkError,
        WebsocketFailedToReconnect,
        ConduitDeleted,

        //My addition - describes all possible states
        Empty
    }
}