using LiteDB;
using Poe2CraftHelper.Core.Affix;
using Poe2CraftHelper.Core.Metadata;

namespace Poe2CraftHelper.Db.Repo;

public class AffixRepo : IDisposable
{
    private readonly LiteDatabase _db;
    private readonly ILiteCollection<AffixFamily> _affixes;
    private readonly ILiteCollection<Metadata> _metadata;
    

    public AffixRepo(string dbPath = "affixRepo.db")
    {
        _db = new LiteDatabase(dbPath);
        _affixes = _db.GetCollection<AffixFamily>("affixes");
        _affixes.EnsureIndex(x => x.Id, true);
        
        _metadata = _db.GetCollection<Metadata>("metadata");
        _metadata.EnsureIndex(x => x.Id, true);
    }
    
    public void SaveMetadata(Metadata m)
    {
        _metadata.Upsert(m);
    }

    public Metadata? GetMetadata(string id)
        => _metadata.FindById(id);
    
    public void Dispose()
    {
        _db?.Dispose();
    }
}