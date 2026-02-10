using System.Diagnostics;
using TheAsyncRace;

Console.WriteLine("--- Starting Day 2 Challenge ---");

var service = new MockApiService();
var stopwatch = new Stopwatch();
var ct = new CancellationTokenSource(TimeSpan.FromSeconds(2));
CancellationToken token = ct.Token;

// PART 1: Sequential (The "Slow" Way)
Console.WriteLine("\nrunning Sequential Fetch...");
stopwatch.Start();
// TODO: Write a loop that awaits service.GetDataAsync(i) one by one.
for (int i = 0; i < 5; i++)
{
    try
    {
        await service.GetStringAsync(5, token);
    }
    catch (OperationCanceledException)
    {
        Console.WriteLine("❌ Operation timed out! The user cancelled or the SLA was breached.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Unexpected error: {ex.Message}");
    }
}
stopwatch.Stop();
Console.WriteLine($"Sequential took: {stopwatch.ElapsedMilliseconds}ms");

// PART 2: Concurrent (The "Fast" Way)
Console.WriteLine("\nrunning Concurrent Fetch...");
stopwatch.Restart();
// TODO: Create a List<Task<string>>, add the tasks, then await Task.WhenAll.
List<Task<string>> fast = new List<Task<string>>();
for (int i = 0; i < 5; i++)
{
    fast.Add(service.GetStringAsync(5, token));
}
try
{
    await Task.WhenAll(fast);
    Console.WriteLine($"Concurrent took: {stopwatch.ElapsedMilliseconds}ms");
}
catch (OperationCanceledException)
{
    Console.WriteLine("❌ Operation timed out! The user cancelled or the SLA was breached.");
}
catch (Exception ex)
{
    Console.WriteLine($"❌ Unexpected error: {ex.Message}");
}
stopwatch.Stop();