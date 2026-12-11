using System.ComponentModel.DataAnnotations;

namespace StudentBalance.API.DTOs;

public class StudentRequestDto
{
    [Required(ErrorMessage = "Укажите имя студента.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажите учебную группу.")]
    public string Group { get; set; } = string.Empty;

    [Range(1, 4, ErrorMessage =
        "Курс обучения должен быть от 1 до 4.")]
    public int Course { get; set; }
}
