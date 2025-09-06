using Poe2CraftHelper.Core.Affix;
using Poe2CraftHelper.Core.Contract;

namespace Poe2CraftHelper.Poe2DbClient.Abstraction;

public interface IAffixParser
{
    List<AffixFamily> Parse(string itemsBackupJson, string parsedSubtype);
}