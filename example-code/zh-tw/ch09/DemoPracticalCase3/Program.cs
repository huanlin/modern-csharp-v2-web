// 案例 3：事件聚合器

Console.WriteLine("案例 3：事件聚合器");
Console.WriteLine(new string('-', 40));

var aggregator = new EventAggregator();

Action<OrderPlaced> orderPlacedHandler = evt =>
    Console.WriteLine($"  [訂單模組] 訂單 {evt.OrderId} 已建立，金額：${evt.Amount}");

// 模組 A 訂閱訂單事件
aggregator.Subscribe(orderPlacedHandler);

// 模組 B 訂閱付款事件
Action<PaymentReceived> paymentHandler = evt =>
    Console.WriteLine($"  [付款模組] 訂單 {evt.OrderId} 付款完成");
aggregator.Subscribe(paymentHandler);

// 模組 C 訂閱所有訂單事件
Action<OrderPlaced> notificationHandler = evt =>
    Console.WriteLine("  [通知模組] 發送訂單確認郵件給客戶");
aggregator.Subscribe(notificationHandler);

Console.WriteLine("發布 OrderPlaced 事件：");
aggregator.Publish(new OrderPlaced("ORD-001", 1500));

Console.WriteLine("\n發布 PaymentReceived 事件：");
aggregator.Publish(new PaymentReceived("ORD-001"));

aggregator.Unsubscribe(orderPlacedHandler);
aggregator.Unsubscribe(paymentHandler);
aggregator.Unsubscribe(notificationHandler);

// 驗證回呼中變更訂閱只影響下次發布。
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
    throw new InvalidOperationException("當次通知快照不符預期。");
aggregator.Publish(new OrderPlaced("TEST-2", 100));
if (firstCount != 1 || nextCount != 1)
    throw new InvalidOperationException("下次通知快照不符預期。");
aggregator.Unsubscribe(next);
aggregator.Publish(new OrderPlaced("TEST-3", 100));
if (nextCount != 1)
    throw new InvalidOperationException("取消訂閱失敗。");

// ============================================================
// 輔助類別
// ============================================================

// 事件聚合器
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
            // 建立快照，避免處理器在通知過程中增減訂閱而破壞列舉
            Delegate[] snapshot = handlers.ToArray();
            foreach (Delegate handler in snapshot)
            {
                ((Action<TEvent>)handler)(eventData);
            }
        }
    }
}
