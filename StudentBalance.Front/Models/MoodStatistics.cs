namespace StudentBalance.Front.Models;

public class MoodStatistics
{
    public int EntryCount { get; set; }

    public double? AverageScore { get; set; }

    public List<int> MostFrequentScores { get; set; } = new();
}