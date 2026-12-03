// ケース 3: イベントアグリゲーター

Console.WriteLine("ケース 3: イベントアグリゲーター");
Console.WriteLine(new string('-', 40));

var aggregator = new EventAggregator();

Action<OrderPlaced> orderPlacedHandler = evt =>
    Console.WriteLine($"  [注文モジュール] 注文 {evt.OrderId} が作成, 金額: ${evt.Amount}");

// モジュール A: 注文イベント購読
aggregator.Subscribe(orderPlacedHandler);

// モジュール B: 入金イベント購読
Action<PaymentReceived> paymentHandler = evt =>
    Console.WriteLine(
        $"  [決済モジュール] 注文 {evt.OrderId} の入金完了");
aggregator.Subscribe(paymentHandler);

// モジュール C: 注文イベント購読
Action<OrderPlaced> notificationHandler = evt =>
    Console.WriteLine("  [通知モジュール] 注文確認メールを送信");
aggregator.Subscribe(notificationHandler);

Console.WriteLine("OrderPlaced イベントを発行:");
aggregator.Publish(new OrderPlaced("ORD-001", 1500));

Console.WriteLine("\nPaymentReceived イベントを発行:");
aggregator.Publish(new PaymentReceived("ORD-001"));

aggregator.Unsubscribe(orderPlacedHandler);
aggregator.Unsubscribe(paymentHandler);
aggregator.Unsubscribe(notificationHandler);

// 購読変更が次回の発行に反映されることを検証する。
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
    throw new InvalidOperationException(
        "今回の通知スナップショットが予想と異なります。");
aggregator.Publish(new OrderPlaced("TEST-2", 100));
if (firstCount != 1 || nextCount != 1)
    throw new InvalidOperationException(
        "次回の通知スナップショットが予想と異なります。");
aggregator.Unsubscribe(next);
aggregator.Publish(new OrderPlaced("TEST-3", 100));
if (nextCount != 1)
    throw new InvalidOperationException("購読解除に失敗しました。");


// ============================================================
// ヘルパークラス
// ============================================================

public record OrderPlaced(string OrderId, decimal Amount);
public record PaymentReceived(string OrderId);

public class EventAggregator
{
    private readonly Dictionary<Type,
        List<Delegate>> _subscribers = new();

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
            // 通知前にスナップショットを取得する。
            Delegate[] snapshot = handlers.ToArray();
            foreach (Delegate handler in snapshot)
            {
                ((Action<TEvent>)handler)(eventData);
            }
        }
    }
}
