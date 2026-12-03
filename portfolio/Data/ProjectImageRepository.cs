
using Npgsql;
using portfolio.Models;

namespace portfolio.Data;

public class ProjectImageRepository
{
    private readonly NpgsqlDataSource _dataSource;

    public ProjectImageRepository(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    public async Task<List<ProjectImage>> GetByProjectIdAsync(long projectId)
    {
        var images = new List<ProjectImage>();

        const string sql = """
            SELECT image_id, project_id, image_url, created_at
            FROM portfolio.project_image
            WHERE project_id = @projectId
            ORDER BY image_id;
            """;

        await using var connection =
            await _dataSource.OpenConnectionAsync();

        await using var command =
            new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("projectId", projectId);

        await using var reader =
            await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            images.Add(new ProjectImage
            {
                ImageId = reader.GetInt64(0),
                ProjectId = reader.GetInt64(1),
                ImageUrl = reader.GetString(2),
                CreatedAt = reader.GetFieldValue<DateTimeOffset>(3)
            });
        }

        return images;
    }

    public async Task AddAsync(
        long projectId,
        string imageUrl,
        NpgsqlConnection connection,
        NpgsqlTransaction transaction)
    {
        const string sql = """
            INSERT INTO portfolio.project_image
                (project_id, image_url)
            VALUES
                (@projectId, @imageUrl);
            """;

        await using var command =
            new NpgsqlCommand(sql, connection, transaction);

        command.Parameters.AddWithValue("projectId", projectId);
        command.Parameters.AddWithValue("imageUrl", imageUrl);

        await command.ExecuteNonQueryAsync();
    }

    public async Task DeleteByProjectIdAsync(
        long projectId,
        NpgsqlConnection connection,
        NpgsqlTransaction transaction)
    {
        const string sql = """
            DELETE FROM portfolio.project_image
            WHERE project_id = @projectId;
            """;

        await using var command =
            new NpgsqlCommand(sql, connection, transaction);

        command.Parameters.AddWithValue("projectId", projectId);

        await command.ExecuteNonQueryAsync();
    }
}
