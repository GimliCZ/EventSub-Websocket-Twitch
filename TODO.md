# TODO

Left out of the December 2026 model update, because both need more than a change of the models.

## Subscription statuses

Twitch can report these statuses, but `SubscriptionStatusTypes` and `StatusProvider` do not know them yet:

* `chat_user_banned`: the user was banned from the broadcaster's chat
* `guest_star_moderator_removed`: the moderator who authorized the subscription is no longer a Guest Star moderator
* `beta_maintenance`: the subscription to a beta type was removed because of maintenance
* `websocket_failed_to_reconnect`: the client did not reconnect in time after a reconnect message
* `conduit_deleted`: the conduit of the subscription was deleted, belongs to [Conduits](#conduits)

Adding the values is not enough, the library also has to react to them. Today:

* `UserSequencer.RevocationMessageProcessingAsync` does not check the status and always subscribes again. After a chat ban Twitch refuses that with 403, which is only logged, as "Invalid Scopes".
* `SubscriptionManager.RunCheckAsync` removes every subscription that is not `enabled` and subscribes again, whatever the reason.
* After a failed reconnect `UserSequencer` shuts down and only logs it, the application gets no event.
* `IEventProvider` has no event that tells the application which subscription was lost and why.

## Conduits

Planned as a separate rework.

* `WebSocketTransport` does not read `conduit_id`, so a subscription does not show which conduit it belongs to. `develop/conduit` already has this property.
* `SubscriptionManager.RunCheckAsync` recognizes its own subscriptions by `session_id`, which conduit subscriptions do not have.
