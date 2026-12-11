namespace StudentBalance.API.DTOs;

public class StudentDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Group { get; set; } = string.Empty;

    public int Course { get; set; }

    public DateTime CreatedAt { get; set; }
}
