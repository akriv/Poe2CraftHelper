using System.Text.Json;
using System.Text.RegularExpressions;
using Poe2CraftHelper.Core.Affix;
using Poe2CraftHelper.Poe2DbClient.Abstraction;

namespace Poe2CraftHelper.Poe2DbClient;

public sealed class Poe2DbAffixParser : IAffixParser
{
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
                var tags = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var m in g)
                {
                    foreach (var span in m.mod_no ?? Enumerable.Empty<string>())
                    {
                        var mt = Regex.Match(span ?? "", "data-tag='([^']+)'");
                        if (mt.Success) tags.Add(mt.Groups[1].Value);
                    }
                }

                var totalTiers = g.Count();
                //Basically here I hope the Poe2db affix data is already ordered by level to calculate tier of affix
                var affixTiers = g.Select((m, index) => new AffixTier
                    {
                        Code = m.Code ?? "",
                        TierName = m.Name ?? "",
                        Level = ToInt(m.Level),
                        Weight = ToInt(m.DropChance),
                        Description = CleanHtml(m.str),
                        Tier = totalTiers - index,
                    })
                    .OrderBy(t => t.Level).ToList();

                var fam = new AffixFamily
                {
                    Name = g.Key.AffixFamilyName, Type = g.Key.Type, AffixForType = parsedSubtype, Keywords = tags, Tiers = affixTiers
                };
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