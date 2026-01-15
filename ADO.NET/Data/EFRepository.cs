using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ADO.NET.Models;
using Microsoft.EntityFrameworkCore;

namespace ADO.NET.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=UserManagementDB;Trusted_Connection=True;");
            }
        }
    }

    public class EFRepository
    {
        private readonly AppDbContext _context;

        public EFRepository()
        {
            _context = new AppDbContext();
            _context.Database.EnsureCreated();
        }

        public void AddUser(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
        }

        public List<User> GetAllUsers()
        {
            return _context.Users.ToList();
        }

        public void UpdateUser(int id, string newName)
        {
            var user = _context.Users.Find(id);
            if (user != null)
            {
                user.Name = newName;
                _context.SaveChanges();
            }
        }

        public void DeleteUser(int id)
        {
            var user = _context.Users.Find(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
            }
        }
    }
}
