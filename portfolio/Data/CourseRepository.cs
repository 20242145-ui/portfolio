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

        public async Task<Course?> GetByIdAsync(int id)
        {
            await using var connection = await _dataSource.OpenConnectionAsync();

            const string sql = """
                SELECT course_id, course_code, course_name, description
                FROM portfolio.course
                WHERE course_id = @course_id
                """;

            await using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("course_id", id);

            await using var reader = await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
            {
                return null;
            }

            return new Course
            {
                CourseId = reader.GetInt32(0),
                CourseCode = reader.GetString(1),
                CourseName = reader.GetString(2),
                Description = reader.IsDBNull(3) ? null : reader.GetString(3)
            };
        }

        public async Task<int> CreateAsync(Course course)
        {
            await using var connection = await _dataSource.OpenConnectionAsync();

            const string sql = """
                INSERT INTO portfolio.course
                    (course_code, course_name, description)
                VALUES
                    (@course_code, @course_name, @description)
                RETURNING course_id
                """;

            await using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("course_code", course.CourseCode);
            command.Parameters.AddWithValue("course_name", course.CourseName);
            command.Parameters.AddWithValue(
                "description",
                (object?)course.Description ?? DBNull.Value);

            return (int)(await command.ExecuteScalarAsync())!;
        }

        public async Task<bool> UpdateAsync(Course course)
        {
            await using var connection = await _dataSource.OpenConnectionAsync();

            const string sql = """
                UPDATE portfolio.course
                SET course_code = @course_code,
                    course_name = @course_name,
                    description = @description
                WHERE course_id = @course_id
                """;

            await using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("course_id", course.CourseId);
            command.Parameters.AddWithValue("course_code", course.CourseCode);
            command.Parameters.AddWithValue("course_name", course.CourseName);
            command.Parameters.AddWithValue(
                "description",
                (object?)course.Description ?? DBNull.Value);

            return await command.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            await using var connection = await _dataSource.OpenConnectionAsync();

            const string sql = """
                DELETE FROM portfolio.course
                WHERE course_id = @course_id
                """;

            await using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("course_id", id);

            return await command.ExecuteNonQueryAsync() > 0;
        }
    }
}