namespace Poe2CraftHelper.Poe2DbClient.Abstraction;

public interface IPageSource
{
    Task<string> EvaluatePageVariableAsyc(string url, string variableName);
    Task<string?> GetPageTextAsync(string url);
}

public interface IClockProvider
{
    DateTime UtcNow { get; }
}