using Microsoft.EntityFrameworkCore;
using StudentBalance.Domain.Entities;
using StudentBalance.Domain.Repositories;
using StudentBalance.Infrastructure.Data;

namespace StudentBalance.Infrastructure.Repositories;

public class MoodEntryRepository : IMoodEntryRepository
{
    private readonly AppDbContext _context;

    public MoodEntryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<MoodEntry>> GetByStudentIdAsync(
        int studentId,
        DateOnly? startDate = null,
        DateOnly? endDate = null)
    {
        var query = _context.MoodEntries
            .Where(m => m.StudentId == studentId);

        if (startDate.HasValue)
        {
            query = query.Where(
                m => m.Date >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(
                m => m.Date <= endDate.Value);
        }

        return await query
            .OrderBy(m => m.Date)
            .ToListAsync();
    }

    public async Task<MoodEntry?> GetByIdAsync(int id)
    {
        return await _context.MoodEntries
            .FindAsync(id);
    }

    public async Task<bool> ExistsForDateAsync(
        int studentId,
        DateOnly date,
        int? excludeEntryId = null)
    {
        var query = _context.MoodEntries
            .Where(m => m.StudentId == studentId
                     && m.Date == date);

        if (excludeEntryId.HasValue)
        {
            query = query.Where(
                m => m.Id != excludeEntryId.Value);
        }

        return await query.AnyAsync();
    }

    public async Task AddAsync(MoodEntry entry)
    {
        await _context.MoodEntries.AddAsync(entry);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(MoodEntry entry)
    {
        _context.MoodEntries.Update(entry);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(MoodEntry entry)
    {
        _context.MoodEntries.Remove(entry);
        await _context.SaveChangesAsync();
    }
}
