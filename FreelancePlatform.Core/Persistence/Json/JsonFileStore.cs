using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace FreelancePlatform.Core.Persistence.Json;

internal class JsonFileStore<T>
{
    private readonly string _filePath;
    private readonly SemaphoreSlim _lock = new(1, 1);
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true
    };

    public JsonFileStore(string filePath)
    {
        _filePath = filePath;
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
    }

    public async Task<List<T>> LoadAsync()
    {
        await _lock.WaitAsync();
        try
        {
            if (!File.Exists(_filePath))
            {
                return new List<T>();
            }
            await using var fs = File.Open(_filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            var data = await JsonSerializer.DeserializeAsync<List<T>>(fs, Options);
            return data ?? new List<T>();
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task SaveAsync(List<T> items)
    {
        await _lock.WaitAsync();
        try
        {
            await using var fs = File.Open(_filePath, FileMode.Create, FileAccess.Write, FileShare.None);
            await JsonSerializer.SerializeAsync(fs, items, Options);
        }
        finally
        {
            _lock.Release();
        }
    }
}
