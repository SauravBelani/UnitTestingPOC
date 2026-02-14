namespace UnitTestingPOC;

/// <summary>
/// Service with async operations - demonstrates async/await testing
/// </summary>
public class AsyncService
{
    public async Task<string> GetDataAsync()
    {
        await Task.Delay(10); // Simulate async work
        return "data";
    }

    public async Task<int> CalculateAsync(int a, int b)
    {
        await Task.Yield();
        return a + b;
    }

    public async Task ThrowAsync()
    {
        await Task.Delay(1);
        throw new InvalidOperationException("Async operation failed");
    }
}
