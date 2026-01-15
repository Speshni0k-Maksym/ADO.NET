using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using ADO.NET.Models;

namespace ADO.NET.Data
{
    public class ADORepository
    {
        private readonly string _connectionString;

        public ADORepository(string connectionString)
        {
            _connectionString = connectionString;
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            var createTableSql = @"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' AND xtype='U')
                CREATE TABLE Users (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    Name NVARCHAR(100) NOT NULL,
                    Email NVARCHAR(100) NOT NULL,
                    CreatedAt DATETIME DEFAULT GETDATE()
                )";

            using var command = new SqlCommand(createTableSql, connection);
            command.ExecuteNonQuery();
        }

        public void AddUser(User user)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            var sql = "INSERT INTO Users (Name, Email) VALUES (@Name, @Email)";
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Name", user.Name);
            command.Parameters.AddWithValue("@Email", user.Email);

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
                    CreatedAt = (DateTime)reader["CreatedAt"]
                });
            }

            return users;
        }

        public void UpdateUser(int id, string newName)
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
    }
}