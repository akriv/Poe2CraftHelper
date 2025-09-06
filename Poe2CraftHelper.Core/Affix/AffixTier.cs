namespace Poe2CraftHelper.Core.Affix;

public struct AffixTier
{
    public AffixTier()
    {
    }

    public string Code { get; set; } = "";
    public string TierName { get; set; } = "";
    public int Level { get; set; } = 0;
    public int Weight { get; set; } = 0;
    public string Description { get; set; } = ""; 
    public int Tier { get; set; } = 0; 
}