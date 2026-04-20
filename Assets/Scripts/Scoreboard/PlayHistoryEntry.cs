using UnityEngine;

public struct PlayHistoryEntry
{
    public string date;
    public float value;

    public PlayHistoryEntry(string d, float v)
    {
        date = d;
        value = v;
    }
}