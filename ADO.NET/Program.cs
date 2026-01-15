namespace ADO.NET
{
    using ADO.NET.Services;

    class Program
    {
        static void Main(string[] args)
        {
            string connectionString = "Server=(LocalDB)\\MSSQLLocalDB;Database=UserManagementDB;Integrated Security=true;";

            try
            {
                var userService = new UserService(connectionString);
                userService.DisplayMenu();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
                Console.ReadLine();
            }
        }
    }
}