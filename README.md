# NServiceBus 10 ISagaNotFoundHandler Test

After upgrading to NServiceBus 10, and migrating to the new ISagaNotFoundHandler, we found that the saga not found handler was triggered in several cases where it was not triggered before.
I created this project to debug what was going on.

We have several cases where there are multiple different sagas in the same service that can handle the same message.
In NServiceBus 9, when a message was received that could be handled by multiple sagas, IHandleSagaNotFound was only triggered if not a single saga was found that could process the message.
But after upgrading to NServiceBus 10 and migrating to ISagaNotFoundHandler, we found that the saga not found handler was triggered in several cases where it was not triggered before.

## First Test
First I tested having two sagas in `TestProjectA`, `FirstSaga` and `SecondSaga`, that both send the same message `SharedSagaCommand` to `TestProjectB`.
The handler `SharedSagaCommandHandler` in `TestProjectB` handles the message and immediatly replies with `SharedSagaReply`.
In this scenario, the ISagaNotFoundHandler in `TestProjectA` is not triggered, which is the expected behavior.

## Second test
I added a third saga `ThirdSaga` to `TestProjectA` that also sends the same message `SharedSagaCommand` to `TestProjectB`, but uses a different correlation property, `CorrelationToken`.
The same handler haneled the message and sent the reply, and the ISagaNotFoundHandler in `TestProjectA` was not triggered, which is the expected behavior.

## Third test
Finally I added a saga to `TestProjectB`, `ReplySaga`, that sends the same reply message `SharedSagaReply` back to `TestProjectA`.
In this scenario, the ISagaNotFoundHandler in `TestProjectA` is triggered for the two other sagas that the message does not correlate to, which is NOT the expected behavior.
This is a change in behaviour from NServiceBus 9 to NServiceBus 10 that as far as I can tell is not documented anywhere.

## Speculation
My guess here is that the reason the first two tests worked as expected, is due to the `NServiceBus.SagaType` header being unchanged when the message is process by a handler, and simply forwarded back to `TestProjectA`.
But since the third test involves a second saga, the `NServiceBus.SagaType` header is removed, and when the message is forwarded back to `TestProjectA` it has to test every possible saga to see if it can be handled, and triggers the not found handler for every saga it tests.

## Suggested change
Do not trigger ISagaNotFoundHandler until every Saga has been tested, and only do it when no Saga has been found that can handle the message, not for every Saga that cannot handle the message.
This will restore the behaviour back to how it was in NServiceBus 9.

Without this change, we'd need to create individual SagaNotFoundHandler for every single Saga, or at least every single one that might handle a reply from the same sub-saga, which is a lot of extra work and maintenance for a change that seems to be an unintended consequence of the new ISagaNotFoundHandler.
