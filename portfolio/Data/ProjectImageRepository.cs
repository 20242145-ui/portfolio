using Npgsql;
using portfolio.Models;

namespace portfolio.Data
{
    public class ProjectImageRepository
    {
        private readonly NpgsqlDataSource _dataSource;

        public ProjectImageRepository(NpgsqlDataSource dataSource)
        {
            _dataSource = dataSource;
        }

        public async Task<List<ProjectImage>> GetByProjectIdAsync(int projectId)
        {
            var images = new List<ProjectImage>();

            await using var connection = await _dataSource.OpenConnectionAsync();

            const string sql = """
                SELECT image_id, project_id, image_url
                FROM portfolio.project_image
                WHERE project_id = @projectId
                ORDER BY image_id
                """;

            await using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("projectId", projectId);

            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                images.Add(new ProjectImage
                {
                    ImageId = reader.GetInt32(0),
                    ProjectId = reader.GetInt32(1),
                    ImageUrl = reader.GetString(2)
                });
            }

            return images;
        }

        public async Task<int> CreateAsync(ProjectImage image)
        {
            await using var connection = await _dataSource.OpenConnectionAsync();

            const string sql = """
                INSERT INTO portfolio.project_image (project_id, image_url)
                VALUES (@projectId, @imageUrl)
                RETURNING image_id
                """;

            await using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("projectId", image.ProjectId);
            command.Parameters.AddWithValue("imageUrl", image.ImageUrl);

            return (int)(await command.ExecuteScalarAsync())!;
        }

        public async Task<bool> DeleteAsync(int imageId)
        {
            await using var connection = await _dataSource.OpenConnectionAsync();

            const string sql = """
                DELETE FROM portfolio.project_image
                WHERE image_id = @imageId
                """;

            await using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("imageId", imageId);

            return await command.ExecuteNonQueryAsync() > 0;
        }
    }
}