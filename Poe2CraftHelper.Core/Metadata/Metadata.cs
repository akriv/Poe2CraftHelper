namespace Poe2CraftHelper.Core.Metadata;

public record Metadata
{
    public required string Id { get; init; } 
    public DateTime FetchedAtUtc { get; set; }
    public string? PatchName { get; set; }
}