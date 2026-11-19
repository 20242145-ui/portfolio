using Npgsql;
using portfolio.Models;

namespace portfolio.Data
{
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

            await using var connection = await _dataSource.OpenConnectionAsync();

            const string sql = """
                SELECT
                    p.project_id,
                    p.course_id,
                    p.title,
                    p.description,
                    p.category,
                    p.project_url,
                    p.created_at,
                    c.course_code,
                    c.course_name
                FROM portfolio.project p
                INNER JOIN portfolio.course c
                    ON p.course_id = c.course_id
                ORDER BY p.project_id
                """;

            await using var command = new NpgsqlCommand(sql, connection);
            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                projects.Add(new Project
                {
                    ProjectId = reader.GetInt32(0),
                    CourseId = reader.GetInt32(1),
                    Title = reader.GetString(2),
                    Description = reader.IsDBNull(3) ? null : reader.GetString(3),
                    Category = reader.GetString(4),
                    ProjectUrl = reader.IsDBNull(5) ? null : reader.GetString(5),
                    CreatedAt = reader.GetDateTime(6),
                    CourseCode = reader.GetString(7),
                    CourseName = reader.GetString(8)
                });
            }

            return projects;
        }

        public async Task<List<Project>> GetByCourseIdAsync(int courseId)
        {
            var projects = new List<Project>();

            await using var connection = await _dataSource.OpenConnectionAsync();

            const string sql = """
                SELECT
                    p.project_id,
                    p.course_id,
                    p.title,
                    p.description,
                    p.category,
                    p.project_url,
                    p.created_at,
                    c.course_code,
                    c.course_name
                FROM portfolio.project p
                INNER JOIN portfolio.course c
                    ON p.course_id = c.course_id
                WHERE p.course_id = @courseId
                ORDER BY p.project_id
                """;

            await using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("courseId", courseId);

            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                projects.Add(new Project
                {
                    ProjectId = reader.GetInt32(0),
                    CourseId = reader.GetInt32(1),
                    Title = reader.GetString(2),
                    Description = reader.IsDBNull(3) ? null : reader.GetString(3),
                    Category = reader.GetString(4),
                    ProjectUrl = reader.IsDBNull(5) ? null : reader.GetString(5),
                    CreatedAt = reader.GetDateTime(6),
                    CourseCode = reader.GetString(7),
                    CourseName = reader.GetString(8)
                });
            }

            return projects;
        }
    }
}