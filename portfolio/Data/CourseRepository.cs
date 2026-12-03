
using Npgsql;
using portfolio.Models;

namespace portfolio.Data;

public class CourseRepository
{
    private readonly NpgsqlDataSource _dataSource;

    public CourseRepository(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    public async Task<List<Course>> GetAllAsync()
    {
        var courses = new List<Course>();

        const string sql = """
            SELECT course_id, course_code, course_name, description
            FROM portfolio.course
            ORDER BY course_code;
            """;

        await using var connection =
            await _dataSource.OpenConnectionAsync();

        await using var command = new NpgsqlCommand(sql, connection);

        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            courses.Add(new Course
            {
                CourseId = reader.GetInt64(0),
                CourseCode = reader.GetString(1),
                CourseName = reader.GetString(2),
                Description = reader.IsDBNull(3)
                    ? null
                    : reader.GetString(3)
            });
        }

        return courses;
    }

    public async Task<Course?> GetByIdAsync(long courseId)
    {
        const string sql = """
            SELECT course_id, course_code, course_name, description
            FROM portfolio.course
            WHERE course_id = @courseId;
            """;

        await using var connection =
            await _dataSource.OpenConnectionAsync();

        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("courseId", courseId);

        await using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        return new Course
        {
            CourseId = reader.GetInt64(0),
            CourseCode = reader.GetString(1),
            CourseName = reader.GetString(2),
            Description = reader.IsDBNull(3)
                ? null
                : reader.GetString(3)
        };
    }

    public async Task AddAsync(Course course)
    {
        const string sql = """
            INSERT INTO portfolio.course
                (course_code, course_name, description)
            VALUES
                (@courseCode, @courseName, @description);
            """;

        await using var connection =
            await _dataSource.OpenConnectionAsync();

        await using var command = new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("courseCode", course.CourseCode);
        command.Parameters.AddWithValue("courseName", course.CourseName);
        command.Parameters.AddWithValue(
            "description",
            (object?)course.Description ?? DBNull.Value);

        await command.ExecuteNonQueryAsync();
    }

    public async Task UpdateAsync(Course course)
    {
        const string sql = """
            UPDATE portfolio.course
            SET course_code = @courseCode,
                course_name = @courseName,
                description = @description
            WHERE course_id = @courseId;
            """;

        await using var connection =
            await _dataSource.OpenConnectionAsync();

        await using var command = new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("courseId", course.CourseId);
        command.Parameters.AddWithValue("courseCode", course.CourseCode);
        command.Parameters.AddWithValue("courseName", course.CourseName);
        command.Parameters.AddWithValue(
            "description",
            (object?)course.Description ?? DBNull.Value);

        await command.ExecuteNonQueryAsync();
    }

    public async Task DeleteAsync(long courseId)
    {
        const string sql = """
            DELETE FROM portfolio.course
            WHERE course_id = @courseId;
            """;

        await using var connection =
            await _dataSource.OpenConnectionAsync();

        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("courseId", courseId);

        await command.ExecuteNonQueryAsync();
    }
}
