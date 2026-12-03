using System.Numerics;

Console.WriteLine($"byte: {Roll<byte>(10)}");
Console.WriteLine($"long: {Roll<long>(100)}");
Console.WriteLine(
    $"float: [0, 1) の値: {Random.Shared.NextBinaryFloat<float>()}");
Console.WriteLine(
    $"Half: [0, 1) の値: {Random.Shared.NextBinaryFloat<Half>()}");

static T Roll<T>(T upperBound)
    where T : IBinaryInteger<T>, IMinMaxValue<T>
    => Random.Shared.NextInteger<T>(T.Zero, upperBound);
