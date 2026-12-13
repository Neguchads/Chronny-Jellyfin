using Jellyfin.Plugin.Doomsday.Packs;
using Jellyfin.Plugin.Doomsday.Paths;

namespace Jellyfin.Plugin.Doomsday.Tests;

public sealed class EpisodeRangeTests
{
    private static PathNode Node(string key, EpisodeRange? range = null, IReadOnlyList<int>? seasons = null) =>
        new() { Key = key, Tmdb = 123, Type = NodeType.Tv, Title = "Fixture", Year = 2000, EpisodeRange = range, Seasons = seasons };

    private static PathPack Pack(params PathNode[] nodes) => new()
    {
        Id = "fixture", Name = "Fixture", Version = 1, Nodes = nodes,
        Routes = new Dictionary<string, PathRoute> { ["chronological"] = new() { Name = "Story", Keys = nodes.Select(n => n.Key).ToArray() } },
    };

    [Fact]
    public void DisjointRangesAreValid()
    {
        Assert.Empty(PackValidator.Validate(Pack(Node("a", new(1, 1, 3)), Node("b", new(1, 4, 7)))));
        Assert.Empty(PackValidator.Validate(Pack(Node("a", new(1, 1, 3)), Node("b", seasons: [2]))));
    }

    [Fact]
    public void OverlapAndInvalidSelectorsAreRejected()
    {
        Assert.NotEmpty(PackValidator.Validate(Pack(Node("a", new(1, 1, 3)), Node("b", new(1, 3, 5)))));
        Assert.NotEmpty(PackValidator.Validate(Pack(Node("a", new(1, 1, 3)), Node("b", seasons: [1]))));
        Assert.NotEmpty(PackValidator.Validate(Pack(Node("a", new(1, 1, 3)), Node("b"))));
        Assert.NotEmpty(PackValidator.Validate(Pack(Node("a", new(1, 5, 2)))));
        Assert.NotEmpty(PackValidator.Validate(Pack(Node("a", new(1, 1, 3), [1]))));
    }

    [Fact]
    public void ExpectedCountsAndStatus()
    {
        var range = new EpisodeRange(0, 2, 5);
        Assert.True(range.Contains(0, 2));
        Assert.False(range.Contains(1, 2));
        Assert.False(range.Contains(0, null));
        Assert.Equal(4, range.Count());
        Assert.Equal(2, new EpisodeProgress(2, 2) { Expected = range.Count() }.Missing);
        Assert.Equal(NodeStatus.InProgress, StatusRules.ForEpisodeRange(5, 3, 3, false));
        Assert.Equal(NodeStatus.Watched, StatusRules.ForEpisodeRange(5, 5, 5, false));
        Assert.Equal(NodeStatus.Missing, StatusRules.ForEpisodeRange(5, 0, 0, false));
    }

    [Fact]
    public void InterleavedJsonPackParsesInRouteOrder()
    {
        using var json = new MemoryStream(System.Text.Encoding.UTF8.GetBytes("""
            {"id":"fixture","name":"Fixture","version":1,
             "nodes":[
               {"key":"a","tmdb":123,"type":"tv","title":"Fixture","year":2000,"episodeRange":{"season":1,"first":1,"last":3}},
               {"key":"movie","tmdb":456,"type":"movie","title":"Film","year":2001},
               {"key":"b","tmdb":123,"type":"tv","title":"Fixture","year":2000,"episodeRange":{"season":1,"first":4,"last":5}}],
             "routes":{"chronological":{"name":"Story","keys":["a","movie","b"]}}}
            """));
        var pack = PackRegistry.Parse(json);
        Assert.Equal(new[] { "a", "movie", "b" }, pack.Routes["chronological"].Keys);
        Assert.Equal(3, pack.Nodes[0].EpisodeRange!.Count());
        Assert.Equal(2, pack.Nodes[2].EpisodeRange!.Count());
    }

    [Fact]
    public void RangeMarksDoNotMarkOtherIntervals()
    {
        Assert.NotEqual(WatchedElsewhere.TitleId(Node("a", new(1, 1, 3))), WatchedElsewhere.TitleId(Node("b", new(1, 4, 7))));
        Assert.NotEqual(WatchedElsewhere.TitleId(Node("a", new(1, 1, 3))), WatchedElsewhere.TitleId(Node("b", seasons: [1])));
        Assert.Equal("tv:123:1", WatchedElsewhere.TitleId(Node("b", seasons: [1])));
    }
}
