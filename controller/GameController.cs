using GameStore.Api.GameDtos;
using GameStore.Api.Service;
using Microsoft.AspNetCore.Mvc;

namespace GameStore.Api.Controller;

[ApiController]
[Route("games")]
public class GameController(IGameService service) : ControllerBase
{
    // GET /games
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await service.GetAllAsync());

    // GET /games/{id}
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var game = await service.GetByIdAsync(id);
        return game is null ? NotFound("Game not found!") : Ok(game);
    }

    // POST /games
    [HttpPost]
    public async Task<IActionResult> Create(GameDto newGame)
    {
        var created = await service.CreateAsync(newGame);
        return Created($"/games/{created.Id}", created);
    }

    // PUT /games/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, GameDto updated)
    {
        var game = await service.UpdateAsync(id, updated);
        return game is null ? NotFound("Game not found!") : Ok(game);
    }

    // DELETE /games/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id) =>
        await service.DeleteAsync(id) ? NoContent() : NotFound("Game not found!");
}
