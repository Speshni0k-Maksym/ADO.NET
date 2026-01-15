using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using ADO.NET.Models;

namespace ADO.NET.Data
{
    public class UserRepository
    {
        private readonly string _connectionString;

        public UserRepository(string connectionString)
        {
            _connectionString = connectionString;
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            string masterConnectionString = _connectionString.Replace("Database=UserManagementDB;", "");

            using (var masterConnection = new SqlConnection(masterConnectionString))
            {
                masterConnection.Open();

                var createDbSql = @"
            IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'UserManagementDB')
            CREATE DATABASE UserManagementDB;";

                using (var command = new SqlCommand(createDbSql, masterConnection))
                {
                    command.ExecuteNonQuery();
                }
            }

            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            var checkTableSql = @"
        IF OBJECT_ID('Users', 'U') IS NOT NULL
            DROP TABLE Users;
        
        CREATE TABLE Users (
            Id INT IDENTITY(1,1) PRIMARY KEY,
            Name NVARCHAR(100) NOT NULL,
            Email NVARCHAR(100) NOT NULL,
            Age INT,
            City NVARCHAR(100),
            CreatedAt DATETIME DEFAULT GETDATE()
        )";

            using var command2 = new SqlCommand(checkTableSql, connection);
            command2.ExecuteNonQuery();

            SeedTestData(connection);
        }

        private void SeedTestData(SqlConnection connection)
        {
            var checkDataSql = "SELECT COUNT(*) FROM Users";
            using var checkCommand = new SqlCommand(checkDataSql, connection);
            var count = (int)checkCommand.ExecuteScalar();

            if (count == 0)
            {
                var insertDataSql = @"
            INSERT INTO Users (Name, Email, Age, City) VALUES
            ('Іван Петренко', 'ivan@example.com', 25, 'Київ'),
            ('Марія Коваль', 'maria@example.com', 30, 'Львів'),
            ('Олександр Шевченко', 'alex@example.com', 22, 'Одеса'),
            ('Наталія Бондар', 'natalia@example.com', 28, 'Харків'),
            ('Андрій Лисенко', 'andrii@example.com', 35, 'Дніпро'),
            ('Оксана Мельник', 'oksana@example.com', 26, 'Вінниця'),
            ('Дмитро Кравченко', 'dmitro@example.com', 31, 'Запоріжжя'),
            ('Тетяна Сидоренко', 'tetiana@example.com', 29, 'Полтава'),
            ('Сергій Іваненко', 'serhii@example.com', 27, 'Чернігів'),
            ('Юлія Павленко', 'yulia@example.com', 24, 'Рівне')";

                using var insertCommand = new SqlCommand(insertDataSql, connection);
                insertCommand.ExecuteNonQuery();
            }
        }

        public void AddUser(User user)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            var sql = "INSERT INTO Users (Name, Email, Age, City) VALUES (@Name, @Email, @Age, @City)";
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Name", user.Name);
            command.Parameters.AddWithValue("@Email", user.Email);
            command.Parameters.AddWithValue("@Age", user.Age);
            command.Parameters.AddWithValue("@City", user.City);

            command.ExecuteNonQuery();
        }

        public List<User> GetAllUsers()
        {
            var users = new List<User>();

            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            var sql = "SELECT * FROM Users";
            using var command = new SqlCommand(sql, connection);

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                users.Add(new User
                {
                    Id = (int)reader["Id"],
                    Name = reader["Name"].ToString(),
                    Email = reader["Email"].ToString(),
                    Age = reader["Age"] != DBNull.Value ? (int)reader["Age"] : 0,
                    City = reader["City"]?.ToString(),
                    CreatedAt = (DateTime)reader["CreatedAt"]
                });
            }

            return users;
        }

        public List<User> GetHalfOfUsers()
        {
            var users = new List<User>();

            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            var sql = @"
                SELECT TOP 50 PERCENT * 
                FROM Users 
                ORDER BY Id";

            using var command = new SqlCommand(sql, connection);

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                users.Add(new User
                {
                    Id = (int)reader["Id"],
                    Name = reader["Name"].ToString(),
                    Email = reader["Email"].ToString(),
                    Age = reader["Age"] != DBNull.Value ? (int)reader["Age"] : 0,
                    City = reader["City"]?.ToString(),
                    CreatedAt = (DateTime)reader["CreatedAt"]
                });
            }

            return users;
        }

        public List<User> GetFirstFourUsers()
        {
            var users = new List<User>();

            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            var sql = "SELECT TOP 4 * FROM Users ORDER BY Id";
            using var command = new SqlCommand(sql, connection);

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                users.Add(new User
                {
                    Id = (int)reader["Id"],
                    Name = reader["Name"].ToString(),
                    Email = reader["Email"].ToString(),
                    Age = reader["Age"] != DBNull.Value ? (int)reader["Age"] : 0,
                    City = reader["City"]?.ToString(),
                    CreatedAt = (DateTime)reader["CreatedAt"]
                });
            }

            return users;
        }

        public List<User> GetUsersSortedBy(string columnName)
        {
            var users = new List<User>();

            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            var validColumns = new List<string> { "Name", "Email", "Age", "City", "CreatedAt", "Id" };
            if (!validColumns.Contains(columnName))
            {
                throw new ArgumentException($"Невірна назва стовпця: {columnName}");
            }

            var sql = $"SELECT * FROM Users ORDER BY {columnName}";
            using var command = new SqlCommand(sql, connection);

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                users.Add(new User
                {
                    Id = (int)reader["Id"],
                    Name = reader["Name"].ToString(),
                    Email = reader["Email"].ToString(),
                    Age = reader["Age"] != DBNull.Value ? (int)reader["Age"] : 0,
                    City = reader["City"]?.ToString(),
                    CreatedAt = (DateTime)reader["CreatedAt"]
                });
            }

            return users;
        }

        public List<User> GetUsersSortedByAgeDesc()
        {
            var users = new List<User>();

            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            var sql = "SELECT * FROM Users ORDER BY Age DESC";
            using var command = new SqlCommand(sql, connection);

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                users.Add(new User
                {
                    Id = (int)reader["Id"],
                    Name = reader["Name"].ToString(),
                    Email = reader["Email"].ToString(),
                    Age = reader["Age"] != DBNull.Value ? (int)reader["Age"] : 0,
                    City = reader["City"]?.ToString(),
                    CreatedAt = (DateTime)reader["CreatedAt"]
                });
            }

            return users;
        }

        public List<User> GetUsersSortedByName()
        {
            var users = new List<User>();

            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            var sql = "SELECT * FROM Users ORDER BY Name";
            using var command = new SqlCommand(sql, connection);

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                users.Add(new User
                {
                    Id = (int)reader["Id"],
                    Name = reader["Name"].ToString(),
                    Email = reader["Email"].ToString(),
                    Age = reader["Age"] != DBNull.Value ? (int)reader["Age"] : 0,
                    City = reader["City"]?.ToString(),
                    CreatedAt = (DateTime)reader["CreatedAt"]
                });
            }

            return users;
        }

        public int GetTotalRowsCount()
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            var sql = "SELECT COUNT(*) FROM Users";
            using var command = new SqlCommand(sql, connection);

            return (int)command.ExecuteScalar();
        }

        public void UpdateUserName(int id, string newName)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            var sql = "UPDATE Users SET Name = @Name WHERE Id = @Id";
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Name", newName);
            command.Parameters.AddWithValue("@Id", id);

            command.ExecuteNonQuery();
        }

        public void DeleteUser(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            var sql = "DELETE FROM Users WHERE Id = @Id";
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", id);

            command.ExecuteNonQuery();
        }

        public User GetUserById(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            var sql = "SELECT * FROM Users WHERE Id = @Id";
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", id);

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return new User
                {
                    Id = (int)reader["Id"],
                    Name = reader["Name"].ToString(),
                    Email = reader["Email"].ToString(),
                    Age = reader["Age"] != DBNull.Value ? (int)reader["Age"] : 0,
                    City = reader["City"]?.ToString(),
                    CreatedAt = (DateTime)reader["CreatedAt"]
                };
            }

            return null;
        }
    }
}