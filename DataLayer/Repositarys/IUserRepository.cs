using StudentApp.Models;

namespace StudentApp.Repository
{
    public interface IUserRepository
    {
        IEnumerable<User> GetAll();
        User? GetById(int id);
        User? Login(string email, string password);
        bool EmailExists(string email);

        // 🔹 NEW
        User? GetUserWithStudents(int userId);

        void Add(User user);
        void Update(User user);
        void Delete(int id);
        void Save();
    }
}
