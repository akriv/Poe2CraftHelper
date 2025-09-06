using Poe2CraftHelper.Core.Contract;
using Poe2CraftHelper.Core.Metadata;
using Poe2CraftHelper.Poe2DbClient.Abstraction;



namespace Poe2CraftHelper.Poe2DbClient;

public class Poe2DbClient(IPageSource pageSource, IAffixParser parser, IClockProvider clock)
    : IAffixDataFetcher
{
    private const string BasePoe2DbUrl = "https://poe2db.tw/us/";
    private const string Poe2DbModifierSuffix = "#ModifiersCalc";
    private const string Poe2DbVariableName = "window.items_backup";
       
    public async Task<FetchResult> FetchAffixesForItemSubtypeAsync(string itemSubType)
    {
        var url = CreatePoe2DbUrlForItemSubtype(itemSubType);
        var json = await pageSource.EvaluatePageVariableAsyc(url, Poe2DbVariableName);
        var patchText = await pageSource.GetPageTextAsync(url);

        var parsed = parser.Parse(json, itemSubType);

        // this part will probably not work
        string? patchLabel = null;
        if (!string.IsNullOrWhiteSpace(patchText))
        {
            var line = patchText.Split('\n')
                .Select(s => s.Trim())
                .FirstOrDefault(s => s.Contains("Updated", StringComparison.OrdinalIgnoreCase)
                                     || s.Contains("Patch", StringComparison.OrdinalIgnoreCase)
                                     || s.Contains("Beta", StringComparison.OrdinalIgnoreCase));
            patchLabel = line;
        }
        return new FetchResult
        {
            AffixList = parsed,
            Metadata = new Metadata()
            {
                Id = itemSubType,
                FetchedAtUtc = clock.UtcNow,
                PatchName = patchLabel
            }
        };
    }

    private static string CreatePoe2DbUrlForItemSubtype(string itemSubType)
    {
        var cleanupItemType = itemSubType.Replace(" ","_").Replace("(","_").Replace(")","");
        return $"{BasePoe2DbUrl}{cleanupItemType}{Poe2DbModifierSuffix}";
    }
}

public sealed class SystemClockProvider: IClockProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}