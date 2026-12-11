namespace StudentBalance.Domain.Entities;

public class Student
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Group { get; private set; } = string.Empty;
    public int Course { get; private set; }
    public DateTime CreatedAt { get; private set; }
    
    public ICollection<MoodEntry> MoodEntries { get; private set; }
        = new List<MoodEntry>();

    private Student()
    {
    }

    public Student(string name, string group, int course)
    {
        UpdateProfile(name, group, course);
        CreatedAt = DateTime.UtcNow;
    }

    public void UpdateProfile(string name, string group, int course)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Имя студента не может быть пустым.");
        }

        if (string.IsNullOrWhiteSpace(group))
        {
            throw new ArgumentException(
                "Учебная группа не может быть пустой.");
        }

        if (course < 1 || course > 4)
        {
            throw new ArgumentException(
                "Курс обучения должен быть от 1 до 4.");
        }

        Name = name.Trim();
        Group = group.Trim();
        Course = course;
    }
}
