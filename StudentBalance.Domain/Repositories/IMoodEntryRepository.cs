using StudentBalance.Domain.Entities;

namespace StudentBalance.Domain.Repositories;

public interface IMoodEntryRepository
{
    Task<List<MoodEntry>> GetByStudentIdAsync(
        int studentId,
        DateOnly? startDate = null,
        DateOnly? endDate = null);

    Task<MoodEntry?> GetByIdAsync(int id);

    Task<bool> ExistsForDateAsync(
        int studentId,
        DateOnly date,
        int? excludeEntryId = null);

    Task AddAsync(MoodEntry entry);

    Task UpdateAsync(MoodEntry entry);

    Task DeleteAsync(MoodEntry entry);
}
