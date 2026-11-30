using System.Collections.Concurrent;
using ThePlatformCore.Models.Licensing;

namespace ThePlatformCore.Services.Licensing;

public interface IActiveUserTracker
{
    bool TryActivate(string userKey, int maxUsers, TimeSpan activeWindow, out int activeUserCount);
    IReadOnlyCollection<ActiveUserInfo> GetActiveUsers(TimeSpan activeWindow);
    void Deactivate(string userKey);
}

public sealed class InMemoryActiveUserTracker : IActiveUserTracker
{
    private readonly ConcurrentDictionary<string, ActiveUserInfo> _activeUsers = new(StringComparer.OrdinalIgnoreCase);
    private readonly object _sync = new();

    public bool TryActivate(string userKey, int maxUsers, TimeSpan activeWindow, out int activeUserCount)
    {
        if (string.IsNullOrWhiteSpace(userKey))
        {
            activeUserCount = GetActiveUsers(activeWindow).Count;
            return true;
        }

        lock (_sync)
        {
            Prune(activeWindow);

            var exists = _activeUsers.ContainsKey(userKey);
            activeUserCount = _activeUsers.Count;

            if (maxUsers > 0 && !exists && activeUserCount >= maxUsers)
            {
                return false;
            }

            _activeUsers[userKey] = new ActiveUserInfo
            {
                UserKey = userKey,
                LastSeenUtc = DateTime.UtcNow
            };

            activeUserCount = _activeUsers.Count;
            return true;
        }
    }

    public IReadOnlyCollection<ActiveUserInfo> GetActiveUsers(TimeSpan activeWindow)
    {
        lock (_sync)
        {
            Prune(activeWindow);
            return _activeUsers.Values
                .OrderByDescending(x => x.LastSeenUtc)
                .ToList()
                .AsReadOnly();
        }
    }

    public void Deactivate(string userKey)
    {
        if (!string.IsNullOrWhiteSpace(userKey))
        {
            _activeUsers.TryRemove(userKey, out _);
        }
    }

    private void Prune(TimeSpan activeWindow)
    {
        var cutoff = DateTime.UtcNow.Subtract(activeWindow);
        foreach (var item in _activeUsers)
        {
            if (item.Value.LastSeenUtc < cutoff)
            {
                _activeUsers.TryRemove(item.Key, out _);
            }
        }
    }
}

public sealed class ActiveUserInfo
{
    public string UserKey { get; set; } = "";
    public DateTime LastSeenUtc { get; set; }
}
