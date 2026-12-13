namespace Jellyfin.Plugin.Doomsday.Paths;

/// <summary>Pure selection of remaining playable IDs, preserving the original order.</summary>
public static class RemainingOrder
{
    public static IReadOnlyList<Guid> Select(IEnumerable<Guid> orderedIds, Func<Guid, bool> isPlayed)
    {
        ArgumentNullException.ThrowIfNull(orderedIds);
        ArgumentNullException.ThrowIfNull(isPlayed);
        return orderedIds.Distinct().Where(id => !isPlayed(id)).ToList();
    }
}
