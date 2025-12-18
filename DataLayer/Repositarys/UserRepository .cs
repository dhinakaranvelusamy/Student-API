using Microsoft.EntityFrameworkCore;
using StudentApp.Data;
using StudentApp.Models;

namespace StudentApp.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _db;

        public UserRepository(AppDbContext db)
        {
            _db = db;
        }

        public IEnumerable<User> GetAll()
        {
            return _db.Users.Include(u => u.Students).ToList();
        }

        public User? GetById(int id)
        {
            return _db.Users.Find(id);
        }

        public User? GetUserWithStudents(int userId)
        {
            return _db.Users
                .Include(u => u.Students)
                .FirstOrDefault(u => u.UserId == userId);
        }

        public User? Login(string email, string password)
        {
            return _db.Users
                .Include(u => u.Students)
                .FirstOrDefault(x => x.Email == email && x.Password == password);
        }

        public bool EmailExists(string email)
        {
            return _db.Users.Any(x => x.Email == email);
        }

        public void Add(User user)
        {
            _db.Users.Add(user);
        }

        public void Update(User user)
        {
            _db.Users.Update(user);
        }

        public void Delete(int id)
        {
            var user = _db.Users.Find(id);
            if (user != null)
                _db.Users.Remove(user);
        }

        public void Save()
        {
            _db.SaveChanges();
        }
    }
}
