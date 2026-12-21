using System.Text.Json;
using System.Text.Json.Serialization;
using Solora.Core.Models;

namespace Solora.Core.Storage;

/// <summary>
/// Stores preferences as JSON in the current user's local application-data folder.
/// Writes are staged to a temporary file and then atomically moved into place.
/// </summary>
public sealed class JsonPreferencesStore
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private readonly string _filePath;
    private readonly SemaphoreSlim _gate = new(1, 1);

    public JsonPreferencesStore(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        _filePath = Path.GetFullPath(filePath);
    }

    public string FilePath => _filePath;

    public async Task<AppPreferences> LoadAsync(CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);

        try
        {
            if (!File.Exists(_filePath))
            {
                return AppPreferences.Default;
            }

            try
            {
                await using var stream = new FileStream(
                    _filePath,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.Read,
                    bufferSize: 4096,
                    options: FileOptions.Asynchronous | FileOptions.SequentialScan);

                var preferences = await JsonSerializer.DeserializeAsync<AppPreferences>(
                    stream,
                    SerializerOptions,
                    cancellationToken).ConfigureAwait(false);

                return preferences ?? AppPreferences.Default;
            }
            catch (JsonException)
            {
                // Preserve a malformed file for diagnostics rather than silently deleting it.
                var backupPath = _filePath + ".corrupt-" +
                    DateTimeOffset.UtcNow.ToString("yyyyMMddHHmmssfff");

                File.Move(_filePath, backupPath, overwrite: false);
                return AppPreferences.Default;
            }
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task SaveAsync(
        AppPreferences preferences,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(preferences);

        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);

        var temporaryPath = _filePath + ".tmp";

        try
        {
            var directory = Path.GetDirectoryName(_filePath);
            if (string.IsNullOrWhiteSpace(directory))
            {
                throw new InvalidOperationException("The preferences file must have a parent directory.");
            }

            Directory.CreateDirectory(directory);

            await using (var stream = new FileStream(
                temporaryPath,
                FileMode.Create,
                FileAccess.Write,
                FileShare.None,
                bufferSize: 4096,
                options: FileOptions.Asynchronous))
            {
                await JsonSerializer.SerializeAsync(
                    stream,
                    preferences,
                    SerializerOptions,
                    cancellationToken).ConfigureAwait(false);

                await stream.FlushAsync(cancellationToken).ConfigureAwait(false);
            }

            File.Move(temporaryPath, _filePath, overwrite: true);
        }
        catch
        {
            TryDeleteTemporaryFile(temporaryPath);
            throw;
        }
        finally
        {
            _gate.Release();
        }
    }

    private static void TryDeleteTemporaryFile(string path)
    {
        try
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
        catch
        {
            // Cleanup must not hide the original persistence exception.
        }
    }
}
