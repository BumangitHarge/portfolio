
using Npgsql;
using portfolio.Models;

namespace portfolio.Data;

public class ProjectRepository
{
    private readonly NpgsqlDataSource _dataSource;

    public ProjectRepository(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    public async Task<List<Project>> GetAllAsync()
    {
        var projects = new List<Project>();

        const string sql = """
            SELECT project_id, course_id, project_name,
                   description, video_url, created_at
            FROM portfolio.project
            ORDER BY project_id;
            """;

        await using var connection =
            await _dataSource.OpenConnectionAsync();

        await using var command =
            new NpgsqlCommand(sql, connection);

        await using var reader =
            await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            projects.Add(MapProject(reader));
        }

        return projects;
    }

    public async Task<Project?> GetByIdAsync(long id)
    {
        const string sql = """
            SELECT project_id, course_id, project_name,
                   description, video_url, created_at
            FROM portfolio.project
            WHERE project_id = @id;
            """;

        await using var connection =
            await _dataSource.OpenConnectionAsync();

        await using var command =
            new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("id", id);

        await using var reader =
            await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return MapProject(reader);
        }

        return null;
    }

    public async Task<long> AddAsync(Project project)
    {
        const string sql = """
            INSERT INTO portfolio.project
                (course_id, project_name, description, video_url)
            VALUES
                (@courseId, @projectName, @description, @videoUrl)
            RETURNING project_id;
            """;

        await using var connection =
            await _dataSource.OpenConnectionAsync();

        await using var command =
            new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("courseId", project.CourseId);
        command.Parameters.AddWithValue("projectName", project.ProjectName);
        command.Parameters.AddWithValue(
            "description",
            (object?)project.Description ?? DBNull.Value);
        command.Parameters.AddWithValue(
            "videoUrl",
            (object?)project.VideoUrl ?? DBNull.Value);

        var result = await command.ExecuteScalarAsync();

        return Convert.ToInt64(result);
    }

    public async Task<bool> UpdateAsync(Project project)
    {
        const string sql = """
            UPDATE portfolio.project
            SET course_id = @courseId,
                project_name = @projectName,
                description = @description,
                video_url = @videoUrl
            WHERE project_id = @projectId;
            """;

        await using var connection =
            await _dataSource.OpenConnectionAsync();

        await using var command =
            new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("projectId", project.ProjectId);
        command.Parameters.AddWithValue("courseId", project.CourseId);
        command.Parameters.AddWithValue("projectName", project.ProjectName);
        command.Parameters.AddWithValue(
            "description",
            (object?)project.Description ?? DBNull.Value);
        command.Parameters.AddWithValue(
            "videoUrl",
            (object?)project.VideoUrl ?? DBNull.Value);

        var affectedRows = await command.ExecuteNonQueryAsync();

        return affectedRows > 0;
    }

    public async Task<bool> DeleteAsync(long id)
    {
        const string sql = """
            DELETE FROM portfolio.project
            WHERE project_id = @id;
            """;

        await using var connection =
            await _dataSource.OpenConnectionAsync();

        await using var command =
            new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("id", id);

        var affectedRows = await command.ExecuteNonQueryAsync();

        return affectedRows > 0;
    }

    private static Project MapProject(NpgsqlDataReader reader)
    {
        return new Project
        {
            ProjectId = reader.GetInt64(0),
            CourseId = reader.GetInt64(1),
            ProjectName = reader.GetString(2),
            Description = reader.IsDBNull(3)
                ? null
                : reader.GetString(3),
            VideoUrl = reader.IsDBNull(4)
                ? null
                : reader.GetString(4),
            CreatedAt = reader.GetFieldValue<DateTimeOffset>(5)
        };
    }
}
