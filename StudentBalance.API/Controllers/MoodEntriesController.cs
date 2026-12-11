using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using StudentBalance.API.DTOs;
using StudentBalance.Domain.Entities;
using StudentBalance.Domain.Repositories;

namespace StudentBalance.API.Controllers;

[ApiController]
[Route("api/moodentries")]
public class MoodEntriesController : ControllerBase
{
    private readonly IMoodEntryRepository _moodRepository;
    private readonly IStudentRepository _studentRepository;

    public MoodEntriesController(
        IMoodEntryRepository moodRepository,
        IStudentRepository studentRepository)
    {
        _moodRepository = moodRepository;
        _studentRepository = studentRepository;
    }

    [HttpGet("student/{studentId:int}")]
    [ProducesResponseType(typeof(List<MoodEntryDto>), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<List<MoodEntryDto>>> GetByStudentId(
        int studentId,
        DateOnly? startDate = null,
        DateOnly? endDate = null)
    {
        if (startDate.HasValue && endDate.HasValue
            && startDate.Value > endDate.Value)
        {
            return BadRequest(new
            {
                message = "Начальная дата не может быть позже конечной."
            });
        }

        var student = await _studentRepository
            .GetByIdAsync(studentId);

        if (student is null)
        {
            return NotFound(new
            {
                message = "Студент не найден."
            });
        }

        var entries = await _moodRepository
            .GetByStudentIdAsync(studentId, startDate, endDate);

        return Ok(entries.Select(ToDto).ToList());
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(MoodEntryDto), 200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<MoodEntryDto>> GetById(int id)
    {
        var entry = await _moodRepository.GetByIdAsync(id);

        if (entry is null)
        {
            return NotFound(new
            {
                message = "Запись настроения не найдена."
            });
        }

        return Ok(ToDto(entry));
    }

    [HttpPost]
    [ProducesResponseType(typeof(MoodEntryDto), 201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<ActionResult<MoodEntryDto>> Create(
        [FromQuery] int studentId,
        MoodEntryRequestDto request)
    {
        if (studentId <= 0)
        {
            return BadRequest(new
            {
                message = "Укажите корректный идентификатор студента."
            });
        }

        var student = await _studentRepository
            .GetByIdAsync(studentId);

        if (student is null)
        {
            return NotFound(new
            {
                message = "Студент не найден."
            });
        }

        try
        {
            var entry = new MoodEntry(
                studentId,
                request.Date!.Value,
                request.Score,
                request.Comment);

            var exists = await _moodRepository
                .ExistsForDateAsync(studentId, entry.Date);

            if (exists)
            {
                return Conflict(new
                {
                    message = "Запись за указанную дату уже существует."
                });
            }

            await _moodRepository.AddAsync(entry);

            return CreatedAtAction(
                nameof(GetById),
                new { id = entry.Id },
                ToDto(entry));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (DbUpdateException ex)
            when (IsUniqueConstraintViolation(ex))
        {
            return Conflict(new
            {
                message = "Запись за указанную дату уже существует."
            });
        }
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<IActionResult> Update(
        int id,
        MoodEntryRequestDto request)
    {
        var entry = await _moodRepository.GetByIdAsync(id);

        if (entry is null)
        {
            return NotFound(new
            {
                message = "Запись настроения не найдена."
            });
        }

        try
        {
            entry.UpdateEntry(
                request.Date!.Value,
                request.Score,
                request.Comment);

            var exists = await _moodRepository
                .ExistsForDateAsync(
                    entry.StudentId,
                    entry.Date,
                    entry.Id);

            if (exists)
            {
                return Conflict(new
                {
                    message = "Запись за указанную дату уже существует."
                });
            }

            await _moodRepository.UpdateAsync(entry);

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (DbUpdateException ex)
            when (IsUniqueConstraintViolation(ex))
        {
            return Conflict(new
            {
                message = "Запись за указанную дату уже существует."
            });
        }
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Delete(int id)
    {
        var entry = await _moodRepository.GetByIdAsync(id);

        if (entry is null)
        {
            return NotFound(new
            {
                message = "Запись настроения не найдена."
            });
        }

        await _moodRepository.DeleteAsync(entry);

        return NoContent();
    }

    [HttpGet("student/{studentId:int}/statistics")]
    [ProducesResponseType(typeof(MoodStatisticsDto), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<MoodStatisticsDto>> GetStatistics(
        int studentId,
        DateOnly? startDate = null,
        DateOnly? endDate = null)
    {
        if (startDate.HasValue && endDate.HasValue
            && startDate.Value > endDate.Value)
        {
            return BadRequest(new
            {
                message = "Начальная дата не может быть позже конечной."
            });
        }

        var student = await _studentRepository
            .GetByIdAsync(studentId);

        if (student is null)
        {
            return NotFound(new
            {
                message = "Студент не найден."
            });
        }

        var entries = await _moodRepository
            .GetByStudentIdAsync(studentId, startDate, endDate);

        if (entries.Count == 0)
        {
            return Ok(new MoodStatisticsDto
            {
                EntryCount = 0,
                AverageScore = null,
                MostFrequentScores = new List<int>()
            });
        }

        var averageScore = Math.Round(
            entries.Average(m => m.Score), 2);

        var groups = entries
            .GroupBy(m => m.Score)
            .Select(g => new
            {
                Score = g.Key,
                Count = g.Count()
            })
            .ToList();

        var maxCount = groups.Max(g => g.Count);

        var mostFrequentScores = groups
            .Where(g => g.Count == maxCount)
            .Select(g => g.Score)
            .OrderBy(score => score)
            .ToList();

        return Ok(new MoodStatisticsDto
        {
            EntryCount = entries.Count,
            AverageScore = averageScore,
            MostFrequentScores = mostFrequentScores
        });
    }

    private static bool IsUniqueConstraintViolation(
        DbUpdateException exception)
    {
        return exception.InnerException is SqliteException
        {
            SqliteExtendedErrorCode: 2067
        };
    }

    private static MoodEntryDto ToDto(MoodEntry entry)
    {
        return new MoodEntryDto
        {
            Id = entry.Id,
            StudentId = entry.StudentId,
            Date = entry.Date,
            Score = entry.Score,
            Comment = entry.Comment
        };
    }
}
