using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class HistoryManagerTests
{
    private const string TestKey = "TestHistoryKey";

    [SetUp]
    public void Setup()
    {
        PlayerPrefs.DeleteKey(TestKey); // Ensure clean slate before each test
    }

    [TearDown]
    public void Teardown()
    {
        PlayerPrefs.DeleteKey(TestKey); // Clean up after test
    }

    [Test]
    public void SaveNewEntry_AddsEntry()
    {
        // Act
        HistoryManager.SaveNewEntry(TestKey, 42.5f);

        // Assert
        string raw = PlayerPrefs.GetString(TestKey);
        Assert.IsTrue(raw.Contains("42.5"));
    }

    [Test]
    public void LoadHistory_ReturnsSavedEntries()
    {
        // Arrange
        for (int i = 0; i < 3; i++)
            HistoryManager.SaveNewEntry(TestKey, 10f + i);

        // Act
        List<PlayHistoryEntry> entries = HistoryManager.LoadHistory(TestKey);

        // Assert
        Assert.AreEqual(3, entries.Count);
        Assert.AreEqual(10f, entries[0].value);
        Assert.AreEqual(11f, entries[1].value);
        Assert.AreEqual(12f, entries[2].value);
    }

    [Test]
    public void SaveNewEntry_CapsAtMaxEntries()
    {
        // Arrange
        for (int i = 0; i < 55; i++) // Save more than 50
            HistoryManager.SaveNewEntry(TestKey, i);

        // Act
        List<PlayHistoryEntry> entries = HistoryManager.LoadHistory(TestKey);

        // Assert
        Assert.AreEqual(50, entries.Count);
        Assert.AreEqual(5f, entries[0].value);  // Oldest (first 5 entries removed)
        Assert.AreEqual(54f, entries[49].value); // Newest
    }

    [Test]
    public void LoadHistory_EmptyIfKeyMissing()
    {
        // Act
        List<PlayHistoryEntry> entries = HistoryManager.LoadHistory("NonExistentKey");

        // Assert
        Assert.IsNotNull(entries);
        Assert.AreEqual(0, entries.Count);
    }

    [Test]
    public void LoadHistory_IgnoresMalformedEntries()
    {
        PlayerPrefs.SetString(TestKey, "2024-06-01,50.2|badData|2024-06-02,notANumber|2024-06-03,30.1");
        PlayerPrefs.Save();

        List<PlayHistoryEntry> entries = HistoryManager.LoadHistory(TestKey);

        Assert.AreEqual(2, entries.Count); // Only two valid records
    }

    [Test]
    public void SaveNewEntry_WorksWhenStartingWithEmptyString()
    {
        PlayerPrefs.SetString(TestKey, ""); // Simulate empty history
        PlayerPrefs.Save();

        HistoryManager.SaveNewEntry(TestKey, 99f);

        string raw = PlayerPrefs.GetString(TestKey);
        Assert.IsTrue(raw.Contains("99"));
    }

    [Test]
    public void SaveNewEntry_RemovesEmptyEntries()
    {
        // Simulate corrupted data: trailing and leading pipes
        PlayerPrefs.SetString(TestKey, "|2024-06-01,40| | |2024-06-02,41||");
        PlayerPrefs.Save();

        HistoryManager.SaveNewEntry(TestKey, 42f);

        var result = PlayerPrefs.GetString(TestKey);
        var records = result.Split('|');
        Assert.IsFalse(System.Array.Exists(records, r => string.IsNullOrWhiteSpace(r)));
    }

    [Test]
    public void SaveNewEntry_UsesInvariantCultureForFloat()
    {
        HistoryManager.SaveNewEntry(TestKey, 42.75f);

        string saved = PlayerPrefs.GetString(TestKey);
        // Should use "." as decimal separator regardless of system locale
        Assert.IsTrue(saved.Contains("42.75"));
    }

    [Test]
    public void SaveNewEntry_DoesNotExceed50()
    {
        for (int i = 0; i < 51; i++)
            HistoryManager.SaveNewEntry(TestKey, i);

        var entries = HistoryManager.LoadHistory(TestKey);
        Assert.AreEqual(50, entries.Count);
        Assert.AreEqual(1f, entries[0].value); // First entry (0) should be dropped
    }
}
