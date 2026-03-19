using System.Collections.Generic;
using System.Threading.Tasks;
using TestCntroller.Models;

namespace TestCntroller.Abstractions.Providers
{
    // Інтерфейс провайдера для TVMaze
    public interface ITvMazeProvider
    {
        IAsyncEnumerable<List<Show>> GetAllPagedAsync(int pagesToLoad = 1);
        Task<Show?> GetByIdAsync(int id);
        Task<List<Show>> SearchAsync(string query);
    }
}