namespace Jellyfin.Plugin.Doomsday.Packs;

/// <summary>Checks a pack's rules: unique keys, well-formed ids, and routes that only use known keys.</summary>
public static partial class PackValidator
{
    /// <summary>Returns every problem found; empty means the pack is valid.</summary>
    /// <param name="pack">The pack to check.</param>
    /// <returns>Human-readable errors.</returns>
    public static IReadOnlyList<string> Validate(PathPack pack)
    {
        ArgumentNullException.ThrowIfNull(pack);
        var errors = new List<string>();
        var keys = new HashSet<string>(StringComparer.Ordinal);

        if (pack.Category is not null && !PackCategories.IsKnown(pack.Category))
        {
            errors.Add($"unknown category '{pack.Category}' (expected one of: {string.Join(", ", PackCategories.Ids)})");
        }

        if (pack.Popularity is < 0 or > 100)
        {
            errors.Add($"popularity {pack.Popularity} is outside 0 to 100");
        }

        foreach (var node in pack.Nodes)
        {
            if (!keys.Add(node.Key))
            {
                errors.Add($"duplicate node key '{node.Key}'");
            }

            if (node.Tmdb <= 0)
            {
                errors.Add($"node '{node.Key}' has no TMDB id");
            }

            if (node.Seasons is not null && node.Type != NodeType.Tv)
            {
                errors.Add($"node '{node.Key}' lists seasons but is not tv");
            }

            if (node.Seasons is { } seasons && (seasons.Count == 0 || seasons.Any(s => s < 0) || seasons.Distinct().Count() != seasons.Count))
            {
                errors.Add($"node '{node.Key}' has invalid or duplicate seasons");
            }

            if (node.EpisodeRange is { } range && (node.Type != NodeType.Tv || node.Seasons is not null || !range.IsValid()))
            {
                errors.Add($"node '{node.Key}' has an invalid episode range");
            }

            if (node.Imdb is not null && !ImdbId().IsMatch(node.Imdb))
            {
                errors.Add($"node '{node.Key}' has an invalid IMDb id '{node.Imdb}' (expected tt followed by digits)");
            }

            if (node.Tvdb is not null && (node.Type != NodeType.Tv || node.Tvdb <= 0))
            {
                errors.Add($"node '{node.Key}' has a TVDB id but is not tv");
            }
        }

        // Seasons of one show share its ids; disagreeing ids mean one of them is wrong.
        foreach (var show in pack.Nodes.GroupBy(n => (n.Type, n.Tmdb)).Where(g => g.Count() > 1))
        {
            if (show.Select(n => n.Imdb).Distinct().Count() > 1 || show.Select(n => n.Tvdb).Distinct().Count() > 1)
            {
                errors.Add($"TMDB {show.Key.Type} {show.Key.Tmdb} has different IMDb or TVDB ids across its nodes");
            }
        }

        // Repeated titles must cover disjoint seasons or episode intervals.
        foreach (var dup in pack.Nodes.GroupBy(n => (n.Type, n.Tmdb)).Where(g => g.Count() > 1))
        {
            var nodes = dup.ToArray();
            for (var i = 0; i < nodes.Length; i++)
            {
                for (var j = i + 1; j < nodes.Length; j++)
                {
                    if (dup.Key.Type != NodeType.Tv || Overlap(nodes[i], nodes[j]))
                    {
                        errors.Add($"TMDB {dup.Key.Type} {dup.Key.Tmdb} has overlapping nodes '{nodes[i].Key}' and '{nodes[j].Key}'");
                    }
                }
            }
        }

        // A character debuts once; listing them twice means one entry is wrong.
        var debuts = pack.Nodes.SelectMany(n => (n.Introduces ?? []).Select(c => (c, where: n.Key)))
            .Concat((pack.Finale?.Introduces ?? []).Select(c => (c, where: "finale")));
        foreach (var dup in debuts.GroupBy(d => d.c.Name.Trim(), StringComparer.OrdinalIgnoreCase).Where(g => g.Count() > 1))
        {
            errors.Add($"character '{dup.Key}' is introduced more than once ({string.Join(", ", dup.Select(d => d.where))})");
        }

        foreach (var (c, where) in debuts)
        {
            if (string.IsNullOrWhiteSpace(c.Name) || string.IsNullOrWhiteSpace(c.Actor))
            {
                errors.Add($"node '{where}' has a character without a name or actor");
            }
        }

        // Curated artwork is a bare TMDB file name; anything else would make the art endpoint a proxy.
        var images = debuts.Select(d => (file: d.c.Image, d.where)).Append((file: pack.Finale?.Backdrop, where: "finale"));
        foreach (var (file, where) in images)
        {
            if (file is not null && !TmdbImageFile.IsValid(file))
            {
                errors.Add($"node '{where}' has an invalid TMDB image '{file}' (expected a file name like abc123.jpg)");
            }
        }

        if (pack.Routes.Count == 0)
        {
            errors.Add("pack has no routes");
        }

        foreach (var (routeId, route) in pack.Routes)
        {
            if (routeId == Paths.CustomRoutes.RouteId)
            {
                errors.Add($"route id '{routeId}' is kept for each person's own order");
            }

            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var key in route.Keys)
            {
                if (!keys.Contains(key))
                {
                    errors.Add($"route '{routeId}' uses unknown key '{key}'");
                }

                if (!seen.Add(key))
                {
                    errors.Add($"route '{routeId}' lists '{key}' twice");
                }
            }
        }

        if (pack.Theme is { } theme)
        {
            if (!AccentColor().IsMatch(theme.Accent ?? string.Empty))
            {
                errors.Add($"theme accent '{theme.Accent}' isn't a colour like #e62429");
            }

            if (!PackTheme.EmblemExists(theme.Emblem))
            {
                errors.Add($"theme emblem '{theme.Emblem}' isn't in web/public/emblems; add one with scripts/emblem.sh");
            }
        }

        return errors;
    }

    private static bool Overlap(PathNode left, PathNode right)
    {
        if (left.EpisodeRange is { } a && right.EpisodeRange is { } b)
        {
            return a.Season == b.Season && a.First <= b.Last && b.First <= a.Last;
        }

        if (left.EpisodeRange is { } range)
        {
            return right.Seasons is null || right.Seasons.Contains(range.Season);
        }

        if (right.EpisodeRange is not null)
        {
            return Overlap(right, left);
        }

        return left.Seasons is null || right.Seasons is null || left.Seasons.Intersect(right.Seasons).Any();
    }

    [System.Text.RegularExpressions.GeneratedRegex("^#[0-9a-fA-F]{6}$")]
    private static partial System.Text.RegularExpressions.Regex AccentColor();

    [System.Text.RegularExpressions.GeneratedRegex("^tt[0-9]{7,10}$")]
    private static partial System.Text.RegularExpressions.Regex ImdbId();
}
