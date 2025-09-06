namespace Poe2CraftHelper.Core.Contract;

public interface IAffixDataFetcher
{
    Task<FetchResult> FetchAffixesForItemSubtypeAsync(string itemSubType);
}