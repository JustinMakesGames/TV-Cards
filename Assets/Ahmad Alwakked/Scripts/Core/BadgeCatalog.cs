// Lijst van alle badges en trofeeën (tekst en drempels). De plaatjes staan in CardMemoryAssets.
public static class BadgeCatalog
{
    public class Info
    {
        public readonly string Id, Title, Description;
        public Info(string id, string title, string description) { Id = id; Title = title; Description = description; }
    }

    public static readonly Info[] All =
    {
        new Info("pair", "First Pair", "Find your first pair"),
        new Info("c3", "Combo x3", "Make a combo of 3"),
        new Info("c5", "Combo Master", "Make a combo of 5"),
        new Info("perf", "Perfect", "Win a level with no mistakes"),
        new Info("fast", "Speedy", "Win a level very fast"),
        new Info("close", "Close Call", "Win a level with 1 life left"),
        new Info("catch", "Heart Catcher", "Catch a running heart"),
        new Info("mouse", "Mouse Snack", "Let the mouse eat a heart"),
        new Info("ghost", "Boo!", "See a heart turn into a ghost"),
        new Info("l3", "Gold Cards", "Reach level 3"),
        new Info("l5", "Champion", "Reach level 5"),
        new Info("col8", "Collector", "Find 8 characters"),
        new Info("col16", "Complete", "Find all characters"),
        new Info("score", "High Score", "Get 3000 points"),
    };

    // Brons, zilver, goud: naam en hoeveel badges je ervoor nodig hebt.
    public static readonly string[] CupNames = { "Bronze", "Silver", "Gold" };
    public static readonly int[] CupNeeded = { 5, 10, 14 };

    public static Info Find(string id)
    {
        foreach (var b in All) if (b.Id == id) return b;
        return null;
    }
}
