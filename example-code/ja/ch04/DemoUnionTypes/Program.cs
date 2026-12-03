Console.WriteLine("=== C# 15 共用体型 ===");

PaymentMethod[] methods =
[
    new Cash(500m),
    new CreditCard("4111-2222-3333-4444", 1200m),
    new BankTransfer("987654321", 800m),
    default
];

foreach (PaymentMethod method in methods)
{
    Console.WriteLine(Describe(method));
}

static string Describe(PaymentMethod method) => method switch
{
    Cash cash => "現金: " + cash.Amount,
    CreditCard card =>
        "クレジットカード " + card.CardNumber + ": " + card.Amount,
    BankTransfer bank =>
        "銀行口座 " + bank.AccountNo + ": " + bank.Amount,
    null => "支払い方法なし"
};

public sealed record class Cash(decimal Amount);
public sealed record class CreditCard(string CardNumber,
    decimal Amount);
public sealed record class BankTransfer(string AccountNo,
    decimal Amount);
public union PaymentMethod(Cash, CreditCard, BankTransfer);
