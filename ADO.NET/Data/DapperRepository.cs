using Microsoft.Data.SqlClient;
using Dapper;
using ADO.NET.Models;

namespace ADO.NET.Data
{

    namespace ADO.NET.Data
    {
        public class DapperRepository
        {
            private readonly string _connectionString;

            public DapperRepository(string connectionString)
            {
                _connectionString = connectionString;
                InitializeDatabase();
            }

            private void InitializeDatabase()
            {
                using var connection = new SqlConnection(_connectionString);

                var createTableSql = @"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' AND xtype='U')
                CREATE TABLE Users (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    Name NVARCHAR(100) NOT NULL,
                    Email NVARCHAR(100) NOT NULL,
                    CreatedAt DATETIME DEFAULT GETDATE()
                )";

                connection.Execute(createTableSql);
            }

            public void AddUser(User user)
            {
                using var connection = new SqlConnection(_connectionString);

                var sql = "INSERT INTO Users (Name, Email) VALUES (@Name, @Email)";
                connection.Execute(sql, new { user.Name, user.Email });
            }

            public List<User> GetAllUsers()
            {
                using var connection = new SqlConnection(_connectionString);

                var sql = "SELECT * FROM Users";
                return connection.Query<User>(sql).ToList();
            }

            public void UpdateUser(int id, string newName)
            {
                using var connection = new SqlConnection(_connectionString);

                var sql = "UPDATE Users SET Name = @Name WHERE Id = @Id";
                connection.Execute(sql, new { Name = newName, Id = id });
            }

            public void DeleteUser(int id)
            {
                using var connection = new SqlConnection(_connectionString);

                var sql = "DELETE FROM Users WHERE Id = @Id";
                connection.Execute(sql, new { Id = id });
            }
        }
    }
}
