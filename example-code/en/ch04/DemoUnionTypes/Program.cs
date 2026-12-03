Console.WriteLine("=== C# 15 union types ===");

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
    Cash cash => "Cash: " + cash.Amount,
    CreditCard card => "Credit card " + card.CardNumber + ": " + card.Amount,
    BankTransfer bank => "Bank account " + bank.AccountNo + ": " + bank.Amount,
    null => "No payment method"
};

public sealed record class Cash(decimal Amount);
public sealed record class CreditCard(string CardNumber, decimal Amount);
public sealed record class BankTransfer(string AccountNo, decimal Amount);
public union PaymentMethod(Cash, CreditCard, BankTransfer);
