using System.ComponentModel.DataAnnotations;

namespace StudentBalance.Front.Models;

public class StudentModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Group { get; set; } = string.Empty;
    public int Course { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class StudentForm
{
    [Required(ErrorMessage = "Укажите имя студента.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажите учебную группу.")]
    public string Group { get; set; } = string.Empty;

    [Range(1, 4, ErrorMessage = "Курс должен быть от 1 до 4.")]
    public int Course { get; set; } = 1;
}