using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TestCntroller.Abstractions.Providers;
using TestCntroller.Models;

namespace TestCntroller.Controllers;

[ApiController] //атрибут контролера
[Route("api/[controller]")] //атрибут url адреси
public class ModelController(IModelProvider _provider) : ControllerBase
{

    // GET: api/model
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ModelInfo>>> GetAll(int skip = 0, int take = 10)
    {
        var items = new List<ModelInfo>();

        await foreach (var item in _provider.ListAsync(skip, take))
        {
            items.Add(item);
        }

        return Ok(items);
    }

    // GET: api/model/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<ModelInfo>> Get(string id)
    {
        //перевірка id
        if(!int.TryParse(id, out var intId))
        {

            return BadRequest(new ErrorMessage
            { 
                Message = "ID має бути числом."
            });//json
        }
        var item = await _provider.GetAsync(id);

        if (item == null) return NotFound();
        return Ok(item);
    }

    [Authorize]
    // POST: api/model
    [HttpPost]
    public async Task<ActionResult<ModelInfo>> Create(ModelRequest request)
    {
        var model = new ModelInfo
        {
            Title = request.Title,
            Notes = request.Notes,
            CreatedAt = DateTimeOffset.UtcNow
        };

        var created = await _provider.CreateAsync(model);

        return Ok(created);
    }


    [Authorize]
    // PUT: api/model/{id}
    [HttpPut("{id}")]
    public async Task<ActionResult<ModelInfo>> Update(string id, [FromBody] ModelRequest modelRequest)
    {
        if (string.IsNullOrWhiteSpace(modelRequest.Title))
        {
            return BadRequest(new ErrorMessage
            {
                Message = "Назва не може бути порожньою."
            });
        }

        var updated = await _provider.UpdateAsync(id, modelRequest);

        if (updated == null)
        {
            return NotFound(new ErrorMessage
            {
                Message = $"Модель з ID {id} не знайдена."
            });
        }

        return Ok(updated);
    }

    // DELETE: api/model/{id}
    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var deleted = await _provider.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }

    [HttpGet("count")]
    public ActionResult<int> GetCount()
    {
        return Ok(_provider.Count);
    }
}