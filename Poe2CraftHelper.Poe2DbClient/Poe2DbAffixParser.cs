using System.Text.Json;
using System.Text.RegularExpressions;
using Poe2CraftHelper.Core.Affix;
using Poe2CraftHelper.Poe2DbClient.Abstraction;

namespace Poe2CraftHelper.Poe2DbClient;

public sealed class Poe2DbAffixParser : IAffixParser
{
    private static readonly Regex TagRegex =
        new(@"data-tag='([^']+)'", RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public List<AffixFamily> Parse(string itemsBackupJson, string parsedSubtype)
    {
        try
        {
            using var doc = JsonDocument.Parse(itemsBackupJson);
            // So far parsing only "normal" property
            if (!doc.RootElement.TryGetProperty("normal", out var normalArray) ||
                normalArray.ValueKind != JsonValueKind.Array)
            {
                return []; // nothing found
            }

            var mods = JsonSerializer.Deserialize<List<Poe2DbMod>>(normalArray.GetRawText()) ?? new();
            var filtered = mods.Where(m => m.ModGenerationTypeID is "1" or "2").ToList();

            var groups = filtered.GroupBy(m => (
                AffixFamilyName: m.ModFamilyList?.FirstOrDefault() ?? m.CorrectGroup ?? "Unknown",
                Type: m.ModGenerationTypeID == "1" ? AffixType.Prefix : AffixType.Suffix));

            var families = new List<AffixFamily>();
            foreach (var g in groups)
            {
                var tags = new List<string>();
                var seen = new HashSet<string>(StringComparer.Ordinal);
                foreach (var m in g)
                {
                    foreach (var span in m.mod_no ?? Enumerable.Empty<string>())
                    {
                        var mt = TagRegex.Match(span);
                        if (!mt.Success) continue;

                        var tag = mt.Groups[1].Value;
                        if (seen.Add(tag))
                            tags.Add(tag);
                    }
                }
                var totalTiers = g.Count();
                //Basically here I hope the Poe2db affix data is already ordered by level to calculate tier of affix
                var affixTiers = g.Select((m, index) => new AffixTier(
                    m.Code ?? "",
                    m.Name ?? "",
                    ToInt(m.Level),
                    ToInt(m.DropChance),
                    CleanHtml(m.str),
                    totalTiers - index
                )).OrderBy(t => t.Level);

                var fam = new AffixFamily
                (parsedSubtype, g.Key.AffixFamilyName, g.Key.Type, tags.ToArray(),
                    affixTiers.ToArray());
                families.Add(fam);
            }

            return families;
        }
        catch (Exception e)
        {
            //idk, i'll think about this later
            return [];
        }
    }

    private static int ToInt(string? s) => int.TryParse(s, out var v) ? v : 0;

    private static string CleanHtml(string? s)
    {
        if (string.IsNullOrWhiteSpace(s)) return "";
        var plain = System.Net.WebUtility.HtmlDecode(s);
        plain = Regex.Replace(plain, "<[^>]+>", "");
        plain = Regex.Replace(plain, "\\s+", " ").Trim();
        return plain;
    }

    private sealed class Poe2DbMod
    {
        public string? Name { get; set; }
        public string? Code { get; set; }
        public string? Level { get; set; }
        public string? ModGenerationTypeID { get; set; }
        public List<string>? ModFamilyList { get; set; }
        public string? DropChance { get; set; }
        public string? str { get; set; }
        public List<string>? fossil_no { get; set; }
        public List<string>? mod_no { get; set; }
        public string? CorrectGroup { get; set; }
    }
}