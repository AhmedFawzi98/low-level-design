namespace AmazonLocker;

public class AccessToken
{
    private readonly string _code;
    private readonly DateTime _expiresAt;
    private readonly Compartment _compartment;
    private readonly TimeSpan TTL = TimeSpan.FromDays(7);

    public AccessToken(string code, Compartment compartment)
    {
        _compartment = compartment;
        _code = code;
        _expiresAt = DateTime.UtcNow.Add(TTL);
    }

    public string GetCode() => _code;

    public bool IsExpired() =>  DateTime.UtcNow >= _expiresAt;

    public Compartment GetCompartment() => _compartment;
}
