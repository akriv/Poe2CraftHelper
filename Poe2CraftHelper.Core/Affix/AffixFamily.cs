namespace Poe2CraftHelper.Core.Affix;

public struct AffixFamily
{
    public AffixFamily()
    {
    }

    public string Id => $"{AffixForType}{Name}";
    public string AffixForType { get; init; } = "";
    public string Name { get; init; } = "";
    public AffixType Type { get; set; } = AffixType.None; 
    public HashSet<string> Keywords { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public List<AffixTier> Tiers { get; set; } = [];
}