namespace backend.Services;

public static class LeadPipeline
{
    public const string New = "new", Contacted = "contacted", Visit = "visit",
        Negotiation = "negotiation", Won = "won", Lost = "lost";

    public static readonly string[] Stages = [New, Contacted, Visit, Negotiation, Won, Lost];

    private static readonly Dictionary<string, string[]> Moves = new()
    {
        [New] = [Contacted, Visit, Negotiation, Lost],
        [Contacted] = [New, Visit, Negotiation, Lost],
        [Visit] = [Contacted, Negotiation, Lost],
        [Negotiation] = [Contacted, Visit, Won, Lost],
        [Won] = [],
        [Lost] = [Contacted],
    };

    public static bool CanMove(string from, string to) => Moves.TryGetValue(from, out var next) && next.Contains(to);
    public static bool IsOpen(string status) => status is not (Won or Lost);
}
