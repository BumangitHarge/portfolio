
using Npgsql;
using portfolio.Models;

namespace portfolio.Data;

public class ProjectManagementService
{
    private readonly NpgsqlDataSource _dataSource;
    private readonly ProjectRepository _projectRepository;
    private readonly ProjectImageRepository _imageRepository;

    public ProjectManagementService(
        NpgsqlDataSource dataSource,
        ProjectRepository projectRepository,
        ProjectImageRepository imageRepository)
    {
        _dataSource = dataSource;
        _projectRepository = projectRepository;
        _imageRepository = imageRepository;
    }

    public async Task<long> AddProjectAsync(
        Project project,
        List<string> imageUrls)
    {
        await using var connection =
            await _dataSource.OpenConnectionAsync();

        await using var transaction =
            await connection.BeginTransactionAsync();

        try
        {
            var projectId = await AddProjectRecordAsync(
                project,
                connection,
                transaction);

            foreach (var imageUrl in imageUrls)
            {
                await _imageRepository.AddAsync(
                    projectId,
                    imageUrl,
                    connection,
                    transaction);
            }

            await transaction.CommitAsync();

            return projectId;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task UpdateProjectAsync(
        Project project,
        List<string> imageUrls)
    {
        await using var connection =
            await _dataSource.OpenConnectionAsync();

        await using var transaction =
            await connection.BeginTransactionAsync();

        try
        {
            await UpdateProjectRecordAsync(
                project,
                connection,
                transaction);

            await _imageRepository.DeleteByProjectIdAsync(
                project.ProjectId,
                connection,
                transaction);

            foreach (var imageUrl in imageUrls)
            {
                await _imageRepository.AddAsync(
                    project.ProjectId,
                    imageUrl,
                    connection,
                    transaction);
            }

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    private async Task<long> AddProjectRecordAsync(
        Project project,
        NpgsqlConnection connection,
        NpgsqlTransaction transaction)
    {
        const string sql = """
            INSERT INTO portfolio.project
                (course_id, project_name, description, video_url)
            VALUES
                (@courseId, @projectName, @description, @videoUrl)
            RETURNING project_id;
            """;

        await using var command =
            new NpgsqlCommand(sql, connection, transaction);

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

    private async Task UpdateProjectRecordAsync(
        Project project,
        NpgsqlConnection connection,
        NpgsqlTransaction transaction)
    {
        const string sql = """
            UPDATE portfolio.project
            SET course_id = @courseId,
                project_name = @projectName,
                description = @description,
                video_url = @videoUrl
            WHERE project_id = @projectId;
            """;

        await using var command =
            new NpgsqlCommand(sql, connection, transaction);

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

        if (affectedRows == 0)
        {
            throw new KeyNotFoundException("Project not found.");
        }
    }
}
