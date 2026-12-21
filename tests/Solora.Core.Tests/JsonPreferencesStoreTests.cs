using Microsoft.VisualStudio.TestTools.UnitTesting;
using Solora.Core.Models;
using Solora.Core.Storage;

namespace Solora.Core.Tests;

[TestClass]
public sealed class JsonPreferencesStoreTests
{
    private string _testDirectory = string.Empty;
    private string _settingsPath = string.Empty;

    [TestInitialize]
    public void SetUp()
    {
        _testDirectory = Path.Combine(
            Path.GetTempPath(),
            "SOLORA.Tests",
            Guid.NewGuid().ToString("N"));

        _settingsPath = Path.Combine(_testDirectory, "settings.json");
    }

    [TestCleanup]
    public void TearDown()
    {
        if (Directory.Exists(_testDirectory))
        {
            Directory.Delete(_testDirectory, recursive: true);
        }
    }

    [TestMethod]
    public async Task LoadAsync_WhenFileDoesNotExist_ReturnsDefaults()
    {
        var store = new JsonPreferencesStore(_settingsPath);

        var preferences = await store.LoadAsync();

        Assert.AreEqual(AppPreferences.CurrentSchemaVersion, preferences.SchemaVersion);
        Assert.AreEqual("System", preferences.Theme);
        Assert.IsFalse(preferences.ReduceMotion);
        Assert.IsFalse(preferences.LaunchAtStartup);
    }

    [TestMethod]
    public async Task SaveAsync_ThenLoadAsync_RoundTripsPreferences()
    {
        var store = new JsonPreferencesStore(_settingsPath);
        var expected = new AppPreferences
        {
            Theme = "Dark",
            ReduceMotion = true,
            LaunchAtStartup = true
        };

        await store.SaveAsync(expected);
        var actual = await store.LoadAsync();

        Assert.AreEqual(expected, actual);
        Assert.IsTrue(File.Exists(_settingsPath));
    }

    [TestMethod]
    public async Task LoadAsync_WhenJsonIsMalformed_PreservesBackupAndReturnsDefaults()
    {
        Directory.CreateDirectory(_testDirectory);
        await File.WriteAllTextAsync(_settingsPath, "{ not valid json");

        var store = new JsonPreferencesStore(_settingsPath);

        var preferences = await store.LoadAsync();

        Assert.AreEqual(AppPreferences.Default, preferences);
        Assert.IsFalse(File.Exists(_settingsPath));
        Assert.IsTrue(Directory.GetFiles(_testDirectory, "settings.json.corrupt-*").Length == 1);
    }

    [TestMethod]
    public async Task SaveAsync_WhenPreferencesAreNull_ThrowsArgumentNullException()
    {
        var store = new JsonPreferencesStore(_settingsPath);

        await Assert.ThrowsAsync<ArgumentNullException>(
            () => store.SaveAsync(null!));
    }
}
