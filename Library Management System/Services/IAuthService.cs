using Library_Management_System.Model;

namespace Library_Management_System.Services
{
    public interface IAuthService
    {
        Task<User> Register(string username, string password);
        Task<User> Login(string username, string password);
    }
}
