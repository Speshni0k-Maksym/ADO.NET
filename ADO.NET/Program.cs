namespace ADO.NET
{
    using ADO.NET.Services;

    class Program
    {
        static void Main(string[] args)
        {
            string connectionString = "Server=(LocalDB)\\MSSQLLocalDB;Integrated Security=true;";

            var userService = new UserService(connectionString);
            userService.DisplayMenu();
        }
    }
}