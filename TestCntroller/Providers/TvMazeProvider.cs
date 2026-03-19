using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TestCntroller.Abstractions.Providers;
using TestCntroller.Models;

namespace TestCntroller.Providers
{
    public class TvMazeProvider : ITvMazeProvider
    {
        private readonly ITVMazeApi _api;

        public TvMazeProvider(ITVMazeApi api)
        {
            _api = api;
        }

        public async IAsyncEnumerable<List<Show>> GetAllPagedAsync(int pagesToLoad = 1)
        {
            for (int page = 0; page < pagesToLoad; page++)
            {
                var shows = await _api.GetShowsAsync(page);
                if (shows == null || shows.Count == 0)
                    yield break;

                yield return shows;
            }
        }

        public async Task<Show?> GetByIdAsync(int id)
        {
            try
            {
                return await _api.GetShowByIdAsync(id);
            }
            catch
            {
                return null;
            }
        }

        public async Task<List<Show>> SearchAsync(string query)
        {
            var rawResults = await _api.SearchShowsRawAsync(query);
            return rawResults
                .Where(r => r.Show != null) // залишаємо тільки не-null
                .Select(r => r.Show!)       // ! повідомляє компілятору, що це точно не null
                .ToList();
        }
    }
}