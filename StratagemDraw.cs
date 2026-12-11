namespace HelldiversRandomizer;

internal static class StratagemDraw
{
    public const int SlotCount = 4;
    public const string AnyCategory = "Toutes catégories";
    private const string BackpackOrSupportWeapon = "Sac à dos ou arme de soutien";

    public static IReadOnlyList<string> Options { get; } =
    [
        AnyCategory,
        StratagemCatalog.SupportWeapon,
        StratagemCatalog.Backpack,
        StratagemCatalog.Vehicle,
        StratagemCatalog.Sentry,
        StratagemCatalog.Emplacement,
        StratagemCatalog.Eagle,
        StratagemCatalog.Orbital,
        BackpackOrSupportWeapon
    ];

    public static string NormalizeOption(string? option) => option switch
    {
        "Tourelle" => StratagemCatalog.Sentry,
        "Barrage" => StratagemCatalog.Orbital,
        string current when Options.Contains(current) => current,
        _ => AnyCategory
    };

    public static Stratagem[]? Draw(IReadOnlySet<string> owned, IReadOnlyList<string> slots)
    {
        var arsenal = StratagemCatalog.All.Where(item => owned.Contains(item.Id)).ToArray();
        var candidates = slots.Select(option => arsenal.Where(item => Matches(option, item.Category)).ToArray()).ToArray();

        foreach (var pool in candidates)
            Random.Shared.Shuffle(pool);

        // Fill the most constrained slots first, but keep the result in display order.
        var slotOrder = Enumerable.Range(0, slots.Count).OrderBy(index => candidates[index].Length).ToArray();
        var result = new Stratagem[slots.Count];
        var used = new HashSet<Stratagem>();

        return FillSlot(0) ? result : null;

        bool FillSlot(int position)
        {
            if (position == slotOrder.Length)
                return true;

            var slot = slotOrder[position];
            foreach (var candidate in candidates[slot])
            {
                if (!used.Add(candidate))
                    continue;

                result[slot] = candidate;
                if (FillSlot(position + 1))
                    return true;

                used.Remove(candidate);
            }

            return false;
        }
    }

    private static bool Matches(string option, string category) => option switch
    {
        AnyCategory => true,
        BackpackOrSupportWeapon => category is StratagemCatalog.Backpack or StratagemCatalog.SupportWeapon,
        _ => option == category
    };
}
