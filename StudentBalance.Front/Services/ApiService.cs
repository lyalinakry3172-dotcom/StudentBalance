using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using StudentBalance.Front.Models;

namespace StudentBalance.Front.Services;

public class ApiService
{
    private readonly HttpClient _http;

    public ApiService(HttpClient http)
    {
        _http = http;
    }

    // Управление студентами

    public async Task<List<StudentModel>> GetStudentsAsync()
    {
        return await GetAsync<List<StudentModel>>(
            "api/students");
    }

    public async Task<StudentModel> GetStudentAsync(int id)
    {
        return await GetAsync<StudentModel>(
            $"api/students/{id}");
    }

    public async Task<StudentModel> CreateStudentAsync(
        StudentForm student)
    {
        using var response = await _http.PostAsJsonAsync(
            "api/students", student);

        await EnsureSuccessAsync(response);

        return (await response.Content
            .ReadFromJsonAsync<StudentModel>())!;
    }

    public async Task UpdateStudentAsync(
        int id, StudentForm student)
    {
        using var response = await _http.PutAsJsonAsync(
            $"api/students/{id}", student);

        await EnsureSuccessAsync(response);
    }

    public async Task DeleteStudentAsync(int id)
    {
        using var response = await _http.DeleteAsync(
            $"api/students/{id}");

        await EnsureSuccessAsync(response);
    }

    // Управление записями дневника

    public async Task<List<MoodEntryModel>> GetMoodEntriesAsync(
        int studentId,
        DateOnly? startDate = null,
        DateOnly? endDate = null)
    {
        var url = $"api/moodentries/student/{studentId}"
            + BuildDateQuery(startDate, endDate);

        return await GetAsync<List<MoodEntryModel>>(url);
    }

    public async Task<MoodEntryModel> GetMoodEntryAsync(int id)
    {
        return await GetAsync<MoodEntryModel>(
            $"api/moodentries/{id}");
    }

    public async Task<MoodEntryModel> CreateMoodEntryAsync(
        int studentId, MoodEntryForm entry)
    {
        using var response = await _http.PostAsJsonAsync(
            $"api/moodentries?studentId={studentId}", entry);

        await EnsureSuccessAsync(response);

        return (await response.Content
            .ReadFromJsonAsync<MoodEntryModel>())!;
    }

    public async Task UpdateMoodEntryAsync(
        int id, MoodEntryForm entry)
    {
        using var response = await _http.PutAsJsonAsync(
            $"api/moodentries/{id}", entry);

        await EnsureSuccessAsync(response);
    }

    public async Task DeleteMoodEntryAsync(int id)
    {
        using var response = await _http.DeleteAsync(
            $"api/moodentries/{id}");

        await EnsureSuccessAsync(response);
    }

    // Получение статистики

    public async Task<MoodStatistics> GetStatisticsAsync(
        int studentId,
        DateOnly? startDate = null,
        DateOnly? endDate = null)
    {
        var url =
            $"api/moodentries/student/{studentId}/statistics"
            + BuildDateQuery(startDate, endDate);

        return await GetAsync<MoodStatistics>(url);
    }

    // Вспомогательные методы

    private async Task<T> GetAsync<T>(string url)
    {
        using var response = await _http.GetAsync(url);

        await EnsureSuccessAsync(response);

        return (await response.Content
            .ReadFromJsonAsync<T>())!;
    }

    private static string BuildDateQuery(
        DateOnly? startDate,
        DateOnly? endDate)
    {
        var parameters = new List<string>();

        if (startDate.HasValue)
        {
            parameters.Add("startDate=" +
                startDate.Value.ToString(
                    "yyyy-MM-dd", CultureInfo.InvariantCulture));
        }

        if (endDate.HasValue)
        {
            parameters.Add("endDate=" +
                endDate.Value.ToString(
                    "yyyy-MM-dd", CultureInfo.InvariantCulture));
        }

        return parameters.Count == 0
            ? string.Empty
            : "?" + string.Join("&", parameters);
    }

    private static async Task EnsureSuccessAsync(
        HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var message =
            $"Ошибка выполнения запроса ({(int)response.StatusCode}).";

        var content = await response.Content.ReadAsStringAsync();

        try
        {
            using var document = JsonDocument.Parse(content);
            var root = document.RootElement;

            if (root.ValueKind == JsonValueKind.Object)
            {
                if (root.TryGetProperty("message", out var error))
                {
                    message = error.GetString() ?? message;
                }
                else if (root.TryGetProperty("errors", out var errors))
                {
                    var messages = new List<string>();

                    foreach (var property in errors.EnumerateObject())
                    {
                        foreach (var item in property.Value.EnumerateArray())
                        {
                            messages.Add(item.GetString() ?? "");
                        }
                    }

                    if (messages.Count > 0)
                    {
                        message = string.Join(" ", messages);
                    }
                }
            }
        }
        catch (JsonException)
        {
            // Используется стандартное сообщение об ошибке.
        }

        throw new HttpRequestException(
            message, null, response.StatusCode);
    }
}
