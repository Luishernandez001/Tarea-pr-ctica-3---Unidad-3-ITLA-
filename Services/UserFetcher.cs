using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using RandomUserConsoleAsync.Models;

namespace RandomUserConsoleAsync.Services;

public class UserFetcher
{
    private readonly IRandomUserClient _client;

    public UserFetcher(IRandomUserClient client)
    {
        _client = client;
    }

    public async Task<List<UserInfo>> FetchUsersAsync(
        int count,
        int maxConcurrency,
        IProgress<(int done, int total)> progress,
        CancellationToken ct)
    {
        var results = new UserInfo[count];
        var semaphore = new SemaphoreSlim(maxConcurrency);
        int done = 0;

        var tasks = Enumerable.Range(0, count).Select(async i =>
        {
            await semaphore.WaitAsync(ct);
            try
            {
                results[i] = await GetWithRetryAsync(ct);
            }
            finally
            {
                semaphore.Release();
                var current = Interlocked.Increment(ref done);
                progress.Report((current, count));
            }
        }).ToList();

        await Task.WhenAll(tasks);
        return results.ToList();
    }

    private async Task<UserInfo> GetWithRetryAsync(CancellationToken ct)
    {
        const int maxRetries = 3;
        int attempt = 0;

        while (true)
        {
            attempt++;
            try
            {
                return await _client.GetRandomUserAsync(ct);
            }
            catch (Exception ex) when (
                ex is HttpRequestException ||
                ex is TaskCanceledException ||
                ex is InvalidOperationException ||
                ex is System.Text.Json.JsonException)
            {
                if (attempt >= maxRetries)
                    throw;

                // Espera corta (simple) antes de reintentar
                await Task.Delay(400 * attempt, ct);
            }
        }
    }
}