using Microsoft.AspNetCore.Mvc;
using StudentBalance.API.DTOs;
using StudentBalance.Domain.Entities;
using StudentBalance.Domain.Repositories;

namespace StudentBalance.API.Controllers;

[ApiController]
[Route("api/students")]
public class StudentsController : ControllerBase
{
    private readonly IStudentRepository _repository;

    public StudentsController(IStudentRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<StudentDto>), 200)]
    public async Task<ActionResult<List<StudentDto>>> GetAll()
    {
        var students = await _repository.GetAllAsync();

        return Ok(students.Select(ToDto).ToList());
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(StudentDto), 200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<StudentDto>> GetById(int id)
    {
        var student = await _repository.GetByIdAsync(id);

        if (student is null)
        {
            return NotFound(new
            {
                message = "Студент не найден."
            });
        }

        return Ok(ToDto(student));
    }

    [HttpPost]
    [ProducesResponseType(typeof(StudentDto), 201)]
    [ProducesResponseType(400)]
    public async Task<ActionResult<StudentDto>> Create(
        StudentRequestDto request)
    {
        try
        {
            var student = new Student(
                request.Name,
                request.Group,
                request.Course);

            await _repository.AddAsync(student);

            return CreatedAtAction(
                nameof(GetById),
                new { id = student.Id },
                ToDto(student));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Update(
        int id,
        StudentRequestDto request)
    {
        var student = await _repository.GetByIdAsync(id);

        if (student is null)
        {
            return NotFound(new
            {
                message = "Студент не найден."
            });
        }

        try
        {
            student.UpdateProfile(
                request.Name,
                request.Group,
                request.Course);

            await _repository.UpdateAsync(student);

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Delete(int id)
    {
        var student = await _repository.GetByIdAsync(id);

        if (student is null)
        {
            return NotFound(new
            {
                message = "Студент не найден."
            });
        }

        await _repository.DeleteAsync(student);

        return NoContent();
    }

    private static StudentDto ToDto(Student student)
    {
        return new StudentDto
        {
            Id = student.Id,
            Name = student.Name,
            Group = student.Group,
            Course = student.Course,
            CreatedAt = student.CreatedAt
        };
    }
}
