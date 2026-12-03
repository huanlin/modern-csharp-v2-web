// Case 3: Event Aggregator

Console.WriteLine("Case 3: Event Aggregator");
Console.WriteLine(new string('-', 40));

var aggregator = new EventAggregator();

Action<OrderPlaced> orderPlacedHandler = evt =>
    Console.WriteLine($"  [Order Module] Order {evt.OrderId} created, Amount: ${evt.Amount}");

// Module A subscribes to order events
aggregator.Subscribe(orderPlacedHandler);

// Module B subscribes to payment events
Action<PaymentReceived> paymentHandler = evt =>
    Console.WriteLine($"  [Payment Module] Order {evt.OrderId} payment completed");
aggregator.Subscribe(paymentHandler);

// Module C subscribes to all order events
Action<OrderPlaced> notificationHandler = evt =>
    Console.WriteLine($"  [Notification Module] Sending order confirmation email to customer");
aggregator.Subscribe(notificationHandler);

Console.WriteLine("Publishing OrderPlaced event:");
aggregator.Publish(new OrderPlaced("ORD-001", 1500));

Console.WriteLine("\nPublishing PaymentReceived event:");
aggregator.Publish(new PaymentReceived("ORD-001"));

aggregator.Unsubscribe(orderPlacedHandler);
aggregator.Unsubscribe(paymentHandler);
aggregator.Unsubscribe(notificationHandler);

// Verify subscription changes affect the next publication.
int firstCount = 0, nextCount = 0;
Action<OrderPlaced> next = _ => nextCount++;
Action<OrderPlaced>? first = null;
first = _ =>
{
    firstCount++;
    aggregator.Unsubscribe(first!);
    aggregator.Subscribe(next);
};
aggregator.Subscribe(first);
aggregator.Publish(new OrderPlaced("TEST-1", 100));
if (firstCount != 1 || nextCount != 0)
    throw new InvalidOperationException("Unexpected current notification snapshot.");
aggregator.Publish(new OrderPlaced("TEST-2", 100));
if (firstCount != 1 || nextCount != 1)
    throw new InvalidOperationException("Unexpected next notification snapshot.");
aggregator.Unsubscribe(next);
aggregator.Publish(new OrderPlaced("TEST-3", 100));
if (nextCount != 1)
    throw new InvalidOperationException("Unsubscription failed.");


// ============================================================
// Helper Classes
// ============================================================

// Event Aggregator
public record OrderPlaced(string OrderId, decimal Amount);
public record PaymentReceived(string OrderId);

public class EventAggregator
{
    private readonly Dictionary<Type, List<Delegate>> _subscribers = new();

    public void Subscribe<TEvent>(Action<TEvent> handler)
    {
        var eventType = typeof(TEvent);

        if (!_subscribers.ContainsKey(eventType))
            _subscribers[eventType] = new List<Delegate>();

        _subscribers[eventType].Add(handler);
    }

    public void Unsubscribe<TEvent>(Action<TEvent> handler)
    {
        var eventType = typeof(TEvent);

        if (_subscribers.TryGetValue(eventType, out var handlers))
        {
            handlers.Remove(handler);

            if (handlers.Count == 0)
                _subscribers.Remove(eventType);
        }
    }

    public void Publish<TEvent>(TEvent eventData)
    {
        var eventType = typeof(TEvent);

        if (_subscribers.TryGetValue(eventType, out var handlers))
        {
            // Take a snapshot before dispatch.
            Delegate[] snapshot = handlers.ToArray();
            foreach (Delegate handler in snapshot)
            {
                ((Action<TEvent>)handler)(eventData);
            }
        }
    }
}
