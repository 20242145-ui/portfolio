
using Npgsql;
using portfolio.Models;

namespace portfolio.Data
{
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

            await using var connection = await _dataSource.OpenConnectionAsync();

            const string sql = """
                SELECT course_id, course_code, course_name, description
                FROM portfolio.course
                ORDER BY course_id
                """;

            await using var command = new NpgsqlCommand(sql, connection);
            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                courses.Add(new Course
                {
                    CourseId = reader.GetInt32(0),
                    CourseCode = reader.GetString(1),
                    CourseName = reader.GetString(2),
                    Description = reader.IsDBNull(3) ? null : reader.GetString(3)
                });
            }

            return courses;
        }
    }
}
