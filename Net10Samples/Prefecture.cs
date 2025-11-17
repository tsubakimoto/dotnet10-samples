namespace Net10Samples;

public class Prefecture
{
    public int Id { get; init; }

    // field keyword usage
    public string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public override string ToString() => $"Id: {Id}, Name: {Name}";
}
