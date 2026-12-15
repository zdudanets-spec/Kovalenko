namespace лаба1;

public static class RaceQuery
{
    public const string AllTracks = "Все трассы";

    public static List<RaceResult> Apply(List<RaceResult> all, string text, string track)
    {
        string query = (text ?? "").Trim();
        string chosenTrack = track ?? AllTracks;

        IEnumerable<RaceResult> result = all;

        if (query.Length > 0)
            result = result.Where(r => r.Driver.Contains(query, StringComparison.OrdinalIgnoreCase));

        if (chosenTrack != AllTracks)
            result = result.Where(r => r.Track == chosenTrack);

        return result.OrderBy(r => r.Id).ToList();
    }
}