using System.Text.Json;
using AnimeQuizMAUI.Models;

namespace AnimeQuizMAUI.Services;

public class TestHistoryService
{
    private readonly string _historyFilePath;
    private readonly JsonSerializerOptions _jsonOptions = new() { WriteIndented = true };
    private readonly SemaphoreSlim _lock = new(1, 1);

    public TestHistoryService()
    {
        _historyFilePath = Path.Combine(FileSystem.AppDataDirectory, "test-history.json");
    }

    public async Task<List<TestRunHistoryItem>> GetHistoryAsync()
    {
        await _lock.WaitAsync();
        try
        {
            if (!File.Exists(_historyFilePath))
                return new List<TestRunHistoryItem>();

            await using var stream = File.OpenRead(_historyFilePath);
            var history = await JsonSerializer.DeserializeAsync<List<TestRunHistoryItem>>(stream, _jsonOptions);
            return history ?? new List<TestRunHistoryItem>();
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task AddRunAsync(Character character)
    {
        await _lock.WaitAsync();
        try
        {
            var history = new List<TestRunHistoryItem>();
            if (File.Exists(_historyFilePath))
            {
                await using var readStream = File.OpenRead(_historyFilePath);
                history = await JsonSerializer.DeserializeAsync<List<TestRunHistoryItem>>(readStream, _jsonOptions)
                    ?? new List<TestRunHistoryItem>();
            }

            history.Insert(0, new TestRunHistoryItem
            {
                TimestampUtc = DateTime.UtcNow,
                CharacterId = character.Id,
                CharacterName = character.Name,
                AnimeName = character.AnimeName
            });

            await using var writeStream = File.Create(_historyFilePath);
            await JsonSerializer.SerializeAsync(writeStream, history, _jsonOptions);
        }
        finally
        {
            _lock.Release();
        }
    }
}
