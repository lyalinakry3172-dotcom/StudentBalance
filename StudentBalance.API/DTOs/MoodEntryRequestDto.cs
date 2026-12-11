using System.ComponentModel.DataAnnotations;

namespace StudentBalance.API.DTOs;

public class MoodEntryRequestDto
{
    [Required(ErrorMessage = "Укажите дату записи.")]
    public DateOnly? Date { get; set; }

    [Range(1, 5, ErrorMessage =
        "Оценка настроения должна быть от 1 до 5.")]
    public int Score { get; set; }

    public string? Comment { get; set; }
}
