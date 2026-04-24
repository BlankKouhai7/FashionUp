using System.Collections.Generic;
using UnityEngine;
using System.Globalization;

public static class HistoryManager
{
    private const int MaxEntries = 50;

    public static List<PlayHistoryEntry> LoadHistory(string key)
    {
        List<PlayHistoryEntry> entries = new List<PlayHistoryEntry>();

        string raw = PlayerPrefs.GetString(key, "");
        if (string.IsNullOrEmpty(raw)) return entries;

        string[] records = raw.Split('|');

        foreach (string record in records)
        {
            string[] parts = record.Split(',');
            if (parts.Length != 2) continue;

            string date = parts[0];
            if (float.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float value))
                entries.Add(new PlayHistoryEntry(date, value));
        }

        return entries;
    }

    public static void SaveNewEntry(string key, float value)
    {
        string date = System.DateTime.Now.ToString("yyyy-MM-dd");
        string newRecord = $"{date},{value.ToString(CultureInfo.InvariantCulture)}";

        List<string> all = new List<string>(PlayerPrefs.GetString(key, "").Split('|'));

        // Remove empty strings
        all.RemoveAll(entry => string.IsNullOrWhiteSpace(entry));

        all.Add(newRecord);

        if (all.Count > MaxEntries)
            all.RemoveAt(0); // remove oldest

        string result = string.Join("|", all);
        PlayerPrefs.SetString(key, result);
        PlayerPrefs.Save();
    }
}