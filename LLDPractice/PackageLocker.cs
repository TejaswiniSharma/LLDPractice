namespace LLDPractice;

public enum CompSize
{
    Small,
    Medium,
    Large
}

public class Package
{
    public string Id { get; }
    public CompSize Size { get; }

    public Package(string id, CompSize size)
    {
        Id = id;
        Size = size;
    }
}

public class Compartment
{
    public int Id { get; }
    public CompSize Size { get; }
    public bool IsOccupied { get; private set; }
    public Package? Package { get; private set; }

    public Compartment(int id, CompSize size)
    {
        Id = id;
        Size = size;
    }

    public void MarkOccupied(Package package)
    {
        IsOccupied = true;
        Package = package;
    }

    public void MarkFree()
    {
        IsOccupied = false;
        Package = null;
    }

    public void Lock() { }
    public void Unlock() { }
}

public class AccessToken
{
    public string Id { get; }
    public Compartment Compartment { get; }
    private readonly DateTime _expiration;
    private static readonly TimeSpan Ttl = TimeSpan.FromDays(7);

    public AccessToken(string id, Compartment compartment)
    {
        Id = id;
        Compartment = compartment;
        _expiration = DateTime.UtcNow.Add(Ttl);
    }

    public bool IsValid() => DateTime.UtcNow < _expiration;
}

public class Locker
{
    private readonly int _lockerId;
    private readonly List<Compartment> _compartments;
    private readonly Dictionary<string, AccessToken> _tokens;
    private readonly object _gate = new();

    public Locker(int lockerId, List<Compartment> compartments)
    {
        _lockerId = lockerId;
        _compartments = compartments;
        _tokens = new Dictionary<string, AccessToken>();
    }

    private Compartment? GetAvailableCompartment(CompSize size)
    {
        foreach (var comp in _compartments)
        {
            if (comp.Size != size) continue;
            if (comp.IsOccupied) continue;
            return comp;
        }
        return null;
    }

    public string DepositItem(Package package)
    {
        lock (_gate)
        {
            var comp = GetAvailableCompartment(package.Size);
            if (comp == null) return string.Empty;

            var tokenId = Guid.NewGuid().ToString();
            var token = new AccessToken(tokenId, comp);
            _tokens[tokenId] = token;
            comp.MarkOccupied(package);
            comp.Lock();

            return tokenId;
        }
    }

    public string PickUpItem(string tokenId)
    {
        if (string.IsNullOrEmpty(tokenId))
            return "InvalidToken";

        lock (_gate)
        {
            if (!_tokens.TryGetValue(tokenId, out var token))
                return "InvalidToken";

            if (!token.IsValid())
                return "ExpiredToken";

            token.Compartment.Unlock();
            token.Compartment.MarkFree();
            _tokens.Remove(tokenId);
            return "PickupSuccess";
        }
    }

    public void CleanUpExpiredItems()
    {
        lock (_gate)
        {
            var expiredKeys = _tokens
                .Where(kvp => !kvp.Value.IsValid())
                .Select(kvp => kvp.Key)
                .ToList();

            foreach (var key in expiredKeys)
            {
                var comp = _tokens[key].Compartment;
                comp.Unlock();
                comp.MarkFree();
                _tokens.Remove(key);
            }
        }
    }
}
