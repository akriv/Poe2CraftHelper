namespace Poe2CraftHelper.Core.Affix;

public record AffixFamily(
    string AffixForType,
    string Name,
    AffixType Type,
    IReadOnlyList<string> Keywords,
    IReadOnlyList<AffixTier> Tiers)
{
    public string Id { get; } = $"{AffixForType}{Name}";
}