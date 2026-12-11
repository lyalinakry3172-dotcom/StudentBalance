using System.ComponentModel.DataAnnotations;

namespace StudentBalance.Front.Models;

public class MoodEntryModel
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public DateOnly Date { get; set; }
    public int Score { get; set; }
    public string? Comment { get; set; }
}

public class MoodEntryForm
{
    [Required(ErrorMessage = "Укажите дату записи.")]
    public DateOnly? Date { get; set; } =
        DateOnly.FromDateTime(DateTime.Today);

    [Range(1, 5, ErrorMessage = "Выберите оценку настроения.")]
    public int Score { get; set; } = 3;

    public string? Comment { get; set; }
}