using Net10Samples;

List<Prefecture> prefectures =
[
    new Prefecture { Id = 1, Name = "Hokkaido" },
    new Prefecture { Id = 2, Name = "Aomori" },
    new Prefecture { Id = 3, Name = "Iwate" },
];

if (prefectures.IsEmpty())
{
    Console.WriteLine("Prefectures is empty.");
    return;
}

prefectures.ForEach(prefecture => Console.WriteLine(prefecture.ToString()));

// non-generic nameof usage
Console.WriteLine();
Console.WriteLine(nameof(IEnumerable<>));
Console.WriteLine(nameof(ICollection<>));
Console.WriteLine(nameof(IReadOnlyCollection<>));
Console.WriteLine(nameof(List<>));
Console.WriteLine(nameof(Dictionary<,>));
Console.WriteLine(nameof(Dictionary<string, int>)); // "Dictionary"
