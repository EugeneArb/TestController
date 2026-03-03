using TestCntroller.Models;

namespace TestCntroller.Abstractions.Providers
{
    public interface IUserProvider : IHostedService
    {
        bool Register(string username, string password);
        User? Login(string username, string password);
        Task<bool> RegisterAsync(string username, string password);

        Task<User?> LoginAsync(string username, string password);
    }
}
