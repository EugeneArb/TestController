using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using TestCntroller.Abstractions.Providers;
using TestCntroller.Models;
using TestCntroller.Providers;

namespace TestCntroller.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TVMazeController : ControllerBase
    {
        private readonly ITvMazeProvider _provider;

        public TVMazeController(ITvMazeProvider provider)
        {
            _provider = provider;
        }

        [HttpGet("paged")]
        public async IAsyncEnumerable<List<Show>> GetPagedShows([FromQuery] int pages = 1)
        {
            if (pages <= 0)
            {
                pages = 1;
            }

            await foreach (var page in _provider.GetAllPagedAsync(pages))
            {
                yield return page;
            }
        }

        [HttpGet("shows/{id}")]
        public async Task<ActionResult<Show>> GetById(int id)
        {
            var show = await _provider.GetByIdAsync(id);
            if (show == null) return NotFound();
            return Ok(show);
        }

        [HttpGet("search")]
        public async Task<ActionResult<List<Show>>> Search([FromQuery] string q)
        {
            var results = await _provider.SearchAsync(q);
            return Ok(results);
        }
    }
}