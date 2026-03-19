using Refit;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Xml.Linq;
using TestCntroller.Models;

namespace TestCntroller.Abstractions.Providers
{
    // Інтерфейс Refit для TVMaze API
    public interface ITVMazeApi
    {
        // 1. Список всіх серіалів (посторінково)
        [Get("/shows")]
        Task<List<Show>> GetShowsAsync([Query] int page = 0);

        // 2. Пошук серіалу по назві
        [Get("/search/shows")]
        Task<List<ShowSearchItem>> SearchShowsRawAsync([Query] string q);

        // 3. Інфо про серіал по ID
        [Get("/shows/{id}")]
        Task<Show> GetShowByIdAsync(int id);
    }

    // Внутрішній клас для мапінгу результату пошуку
    public class ShowSearchItem
    {
        public Show? Show { get; set; }
    }
}