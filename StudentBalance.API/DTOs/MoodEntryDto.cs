namespace StudentBalance.API.DTOs;

public class MoodEntryDto
{
    public int Id { get; set; }

    public int StudentId { get; set; }

    public DateOnly Date { get; set; }

    public int Score { get; set; }

    public string? Comment { get; set; }
}
