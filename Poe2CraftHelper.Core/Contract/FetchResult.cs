using Poe2CraftHelper.Core.Affix;

namespace Poe2CraftHelper.Core.Contract;

public sealed class FetchResult
{
    public List<AffixFamily> AffixList { get; set; } = new();
    public Metadata.Metadata Metadata { get; set; } = new() { Id = "" };
    
}