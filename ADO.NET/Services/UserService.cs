using ADO.NET.Data;
using ADO.NET.Data.ADO.NET.Data;
using ADO.NET.Models;
using System;
using System.Collections.Generic;

namespace ADO.NET.Services
{
    public class UserService
    {
        private readonly ADORepository _adoRepository;
        private readonly DapperRepository _dapperRepository;
        private readonly EFRepository _efRepository;

        public UserService(string connectionString)
        {
            _adoRepository = new ADORepository(connectionString);
            _dapperRepository = new DapperRepository(connectionString);
            _efRepository = new EFRepository();
        }

        public void DisplayMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== User Management System ===");
                Console.WriteLine("1. Add User (ADO.NET)");
                Console.WriteLine("2. Add User (Dapper)");
                Console.WriteLine("3. Add User (EF Core)");
                Console.WriteLine("4. View All Users (ADO.NET)");
                Console.WriteLine("5. View All Users (Dapper)");
                Console.WriteLine("6. View All Users (EF Core)");
                Console.WriteLine("7. Update User Name");
                Console.WriteLine("8. Delete User");
                Console.WriteLine("9. Exit");
                Console.Write("Select option: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddUserADO();
                        break;
                    case "2":
                        AddUserDapper();
                        break;
                    case "3":
                        AddUserEF();
                        break;
                    case "4":
                        ViewUsersADO();
                        break;
                    case "5":
                        ViewUsersDapper();
                        break;
                    case "6":
                        ViewUsersEF();
                        break;
                    case "7":
                        UpdateUserName();
                        break;
                    case "8":
                        DeleteUser();
                        break;
                    case "9":
                        return;
                    default:
                        Console.WriteLine("Invalid option!");
                        break;
                }

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
        }

        private void AddUserADO()
        {
            Console.Write("Enter name: ");
            var name = Console.ReadLine();
            Console.Write("Enter email: ");
            var email = Console.ReadLine();

            var user = new User { Name = name, Email = email };
            _adoRepository.AddUser(user);
            Console.WriteLine("User added successfully with ADO.NET!");
        }

        private void AddUserDapper()
        {
            Console.Write("Enter name: ");
            var name = Console.ReadLine();
            Console.Write("Enter email: ");
            var email = Console.ReadLine();

            var user = new User { Name = name, Email = email };
            _dapperRepository.AddUser(user);
            Console.WriteLine("User added successfully with Dapper!");
        }

        private void AddUserEF()
        {
            Console.Write("Enter name: ");
            var name = Console.ReadLine();
            Console.Write("Enter email: ");
            var email = Console.ReadLine();

            var user = new User { Name = name, Email = email };
            _efRepository.AddUser(user);
            Console.WriteLine("User added successfully with EF Core!");
        }

        private void ViewUsersADO()
        {
            var users = _adoRepository.GetAllUsers();
            DisplayUsers(users, "ADO.NET");
        }

        private void ViewUsersDapper()
        {
            var users = _dapperRepository.GetAllUsers();
            DisplayUsers(users, "Dapper");
        }

        private void ViewUsersEF()
        {
            var users = _efRepository.GetAllUsers();
            DisplayUsers(users, "EF Core");
        }

        private void DisplayUsers(List<User> users, string method)
        {
            Console.WriteLine($"\n=== Users ({method}) ===");
            if (users.Count == 0)
            {
                Console.WriteLine("No users found.");
                return;
            }

            foreach (var user in users)
            {
                Console.WriteLine($"ID: {user.Id}, Name: {user.Name}, Email: {user.Email}, Created: {user.CreatedAt:yyyy-MM-dd}");
            }
        }

        private void UpdateUserName()
        {
            Console.Write("Enter user ID to update: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID!");
                return;
            }

            Console.Write("Enter new name: ");
            var newName = Console.ReadLine();

            Console.WriteLine("\nChoose method:");
            Console.WriteLine("1. ADO.NET");
            Console.WriteLine("2. Dapper");
            Console.WriteLine("3. EF Core");
            Console.Write("Select: ");

            var method = Console.ReadLine();

            switch (method)
            {
                case "1":
                    _adoRepository.UpdateUser(id, newName);
                    Console.WriteLine("Updated with ADO.NET!");
                    break;
                case "2":
                    _dapperRepository.UpdateUser(id, newName);
                    Console.WriteLine("Updated with Dapper!");
                    break;
                case "3":
                    _efRepository.UpdateUser(id, newName);
                    Console.WriteLine("Updated with EF Core!");
                    break;
                default:
                    Console.WriteLine("Invalid method!");
                    break;
            }
        }

        private void DeleteUser()
        {
            Console.Write("Enter user ID to delete: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID!");
                return;
            }

            Console.WriteLine("\nChoose method:");
            Console.WriteLine("1. ADO.NET");
            Console.WriteLine("2. Dapper");
            Console.WriteLine("3. EF Core");
            Console.Write("Select: ");

            var method = Console.ReadLine();

            switch (method)
            {
                case "1":
                    _adoRepository.DeleteUser(id);
                    Console.WriteLine("Deleted with ADO.NET!");
                    break;
                case "2":
                    _dapperRepository.DeleteUser(id);
                    Console.WriteLine("Deleted with Dapper!");
                    break;
                case "3":
                    _efRepository.DeleteUser(id);
                    Console.WriteLine("Deleted with EF Core!");
                    break;
                default:
                    Console.WriteLine("Invalid method!");
                    break;
            }
        }
    }
}