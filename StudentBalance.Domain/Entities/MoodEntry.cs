namespace StudentBalance.Domain.Entities;

public class MoodEntry
{
    public int Id { get; private set; }
    public int StudentId { get; private set; }
    public DateOnly Date { get; private set; }
    public int Score { get; private set; }
    public string? Comment { get; private set; }
    public Student Student { get; private set; } = null!;

    private MoodEntry()
    {
    }

    public MoodEntry(
        int studentId,
        DateOnly date,
        int score,
        string? comment)
    {
        if (studentId <= 0)
        {
            throw new ArgumentException(
                "Некорректный идентификатор студента.");
        }

        StudentId = studentId;

        UpdateEntry(date, score, comment);
    }

    public void UpdateEntry(
        DateOnly date,
        int score,
        string? comment)
    {
        if (date > DateOnly.FromDateTime(DateTime.Today))
        {
            throw new ArgumentException(
                "Дата записи не может быть позже текущей даты.");
        }

        if (score < 1 || score > 5)
        {
            throw new ArgumentException(
                "Оценка настроения должна быть от 1 до 5.");
        }

        Date = date;
        Score = score;

        Comment = string.IsNullOrWhiteSpace(comment)
            ? null
            : comment.Trim();
    }
}
