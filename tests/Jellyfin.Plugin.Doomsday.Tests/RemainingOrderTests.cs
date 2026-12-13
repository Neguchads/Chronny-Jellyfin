using Jellyfin.Plugin.Doomsday.Paths;

namespace Jellyfin.Plugin.Doomsday.Tests;

public sealed class RemainingOrderTests
{
    [Fact]
    public void KeepsUnplayedItemsInRouteOrderAndDeduplicates()
    {
        var a = Guid.NewGuid();
        var b = Guid.NewGuid();
        var c = Guid.NewGuid();
        var d = Guid.NewGuid();
        Assert.Equal(new[] { a, c, d }, RemainingOrder.Select([a, b, c, a, d], id => id == b));
    }

    [Fact]
    public void AllPlayedOrEmptyProducesNoItems()
    {
        Assert.Empty(RemainingOrder.Select([Guid.NewGuid()], _ => true));
        Assert.Empty(RemainingOrder.Select([], _ => false));
    }
}
