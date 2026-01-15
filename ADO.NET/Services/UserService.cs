using System;
using System.Collections.Generic;
using ADO.NET.Data;
using ADO.NET.Models;

namespace ADO.NET.Services
{
    public class UserService
    {
        private readonly UserRepository _repository;

        public UserService(string connectionString)
        {
            _repository = new UserRepository(connectionString);
        }

        public void DisplayMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== User Management System ===");
                Console.WriteLine("1. Додати користувача");
                Console.WriteLine("2. Редагувати ім'я користувача");
                Console.WriteLine("3. Видалити користувача");
                Console.WriteLine("4. Показати всіх користувачів");
                Console.WriteLine("5. Показати половину користувачів");
                Console.WriteLine("6. Показати перших 4 користувачів");
                Console.WriteLine("7. Сортувати за ім'ям");
                Console.WriteLine("8. Сортувати за віком (спадання)");
                Console.WriteLine("9. Сортувати за обраним стовпцем");
                Console.WriteLine("10. Загальна кількість користувачів");
                Console.WriteLine("11. Знайти користувача по ID");
                Console.WriteLine("0. Вихід");
                Console.Write("Оберіть опцію: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddUser();
                        break;
                    case "2":
                        UpdateUserName();
                        break;
                    case "3":
                        DeleteUser();
                        break;
                    case "4":
                        ShowAllUsers();
                        break;
                    case "5":
                        ShowHalfUsers();
                        break;
                    case "6":
                        ShowFirstFourUsers();
                        break;
                    case "7":
                        ShowUsersSortedByName();
                        break;
                    case "8":
                        ShowUsersSortedByAgeDesc();
                        break;
                    case "9":
                        ShowUsersSortedByColumn();
                        break;
                    case "10":
                        ShowTotalRowsCount();
                        break;
                    case "11":
                        FindUserById();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Невірний вибір!");
                        break;
                }

                Console.WriteLine("\nНатисніть будь-яку клавішу для продовження...");
                Console.ReadKey();
            }
        }

        private void AddUser()
        {
            Console.Write("Введіть ім'я: ");
            var name = Console.ReadLine();
            Console.Write("Введіть email: ");
            var email = Console.ReadLine();
            Console.Write("Введіть вік: ");
            var ageInput = Console.ReadLine();
            Console.Write("Введіть місто: ");
            var city = Console.ReadLine();

            if (!int.TryParse(ageInput, out int age))
            {
                age = 0;
            }

            var user = new User
            {
                Name = name,
                Email = email,
                Age = age,
                City = city
            };

            _repository.AddUser(user);
            Console.WriteLine("Користувача додано успішно!");
        }

        private void UpdateUserName()
        {
            Console.Write("Введіть ID користувача для оновлення: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Невірний ID!");
                return;
            }

            Console.Write("Введіть нове ім'я: ");
            var newName = Console.ReadLine();

            _repository.UpdateUserName(id, newName);
            Console.WriteLine("Ім'я оновлено успішно!");
        }

        private void DeleteUser()
        {
            Console.Write("Введіть ID користувача для видалення: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Невірний ID!");
                return;
            }

            _repository.DeleteUser(id);
            Console.WriteLine("Користувача видалено успішно!");
        }

        private void ShowAllUsers()
        {
            var users = _repository.GetAllUsers();
            DisplayUsers(users, "Всі користувачі");
        }

        private void ShowHalfUsers()
        {
            var users = _repository.GetHalfOfUsers();
            DisplayUsers(users, "Перша половина користувачів");
        }

        private void ShowFirstFourUsers()
        {
            var users = _repository.GetFirstFourUsers();
            DisplayUsers(users, "Перші 4 користувачі");
        }

        private void ShowUsersSortedByName()
        {
            var users = _repository.GetUsersSortedByName();
            DisplayUsers(users, "Користувачі відсортовані за ім'ям");
        }

        private void ShowUsersSortedByAgeDesc()
        {
            var users = _repository.GetUsersSortedByAgeDesc();
            DisplayUsers(users, "Користувачі відсортовані за віком (спадання)");
        }

        private void ShowUsersSortedByColumn()
        {
            Console.WriteLine("Доступні стовпці для сортування: Id, Name, Email, Age, City, CreatedAt");
            Console.Write("Введіть назву стовпця для сортування: ");
            var columnName = Console.ReadLine();

            try
            {
                var users = _repository.GetUsersSortedBy(columnName);
                DisplayUsers(users, $"Користувачі відсортовані за {columnName}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private void ShowTotalRowsCount()
        {
            var count = _repository.GetTotalRowsCount();
            Console.WriteLine($"Загальна кількість користувачів: {count}");
        }

        private void FindUserById()
        {
            Console.Write("Введіть ID користувача: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Невірний ID!");
                return;
            }

            var user = _repository.GetUserById(id);
            if (user != null)
            {
                Console.WriteLine($"\nID: {user.Id}");
                Console.WriteLine($"Ім'я: {user.Name}");
                Console.WriteLine($"Email: {user.Email}");
                Console.WriteLine($"Вік: {user.Age}");
                Console.WriteLine($"Місто: {user.City}");
                Console.WriteLine($"Дата створення: {user.CreatedAt:yyyy-MM-dd}");
            }
            else
            {
                Console.WriteLine("Користувача не знайдено!");
            }
        }

        private void DisplayUsers(List<User> users, string title)
        {
            Console.WriteLine($"\n=== {title} ===");

            if (users.Count == 0)
            {
                Console.WriteLine("Користувачі не знайдені.");
                return;
            }

            Console.WriteLine($"Кількість: {users.Count}\n");
            Console.WriteLine(new string('-', 80));
            Console.WriteLine($"{"ID",-5} {"Ім'я",-20} {"Email",-25} {"Вік",-5} {"Місто",-15} {"Створено"}");
            Console.WriteLine(new string('-', 80));

            foreach (var user in users)
            {
                Console.WriteLine($"{user.Id,-5} {user.Name,-20} {user.Email,-25} {user.Age,-5} {user.City,-15} {user.CreatedAt:yyyy-MM-dd}");
            }

            Console.WriteLine(new string('-', 80));
        }
    }
}