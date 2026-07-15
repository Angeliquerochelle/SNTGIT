namespace SCC_SNAP_Track.Services;

public class OtpService
{
    private static readonly Dictionary<string, (string Code, DateTime Expiry)> _store = [];

    public string Generate(string email)
    {
        var code = Random.Shared.Next(100000, 999999).ToString();
        _store[email.ToLower()] = (code, DateTime.UtcNow.AddSeconds(60)); // ← 60 seconds
        return code;
    }

    public bool Validate(string email, string code)
    {
        var key = email.ToLower();
        if (!_store.TryGetValue(key, out var entry)) return false;
        if (DateTime.UtcNow > entry.Expiry) { _store.Remove(key); return false; }
        if (entry.Code != code) return false;
        _store.Remove(key);
        return true;
    }
}