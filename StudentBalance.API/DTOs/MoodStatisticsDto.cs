namespace StudentBalance.API.DTOs;

public class MoodStatisticsDto
{
    public int EntryCount { get; set; }

    public double? AverageScore { get; set; }

    public List<int> MostFrequentScores { get; set; }
        = new List<int>();
}
