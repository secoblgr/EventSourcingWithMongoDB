using EventStore.Client;

namespace Shared.Services.Abstraction
{
    public interface IEventStoreService
    {
        //event store eklemek için kullaacagımız fonk.
        Task AppendToStreamAsync(string stream, IEnumerable<EventData> eventData);

        //event oluşturmamızı sağlayacacak fonk.
        EventData GenerateEventData(object @event);
        Task SubscribeToStreamAsync(string stream, Func<StreamSubscription, ResolvedEvent, CancellationToken, Task> eventAppeared);
    }
}
