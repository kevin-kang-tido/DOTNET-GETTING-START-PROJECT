using GameStore.Api.Domain;
using GameStore.Api.GameDtos;
using GameStore.Api.Repository;

namespace GameStore.Api.Service.ServiceImpl;

public class GameServiceImpl(IGameRepository repository) : IGameService
{
    public async Task<List<GameDto>> GetAllAsync() =>
        (await repository.GetAllAsync()).Select(ToDto).ToList();

    public async Task<GameDto?> GetByIdAsync(int id)
    {
        var game = await repository.GetByIdAsync(id);
        return game is null ? null : ToDto(game);
    }

    public async Task<GameDto> CreateAsync(GameDto newGame)
    {
        var game = new Game
        {
            Name = newGame.Name,
            Genre = newGame.Genre,
            Price = newGame.Price,
            ReleaseDate = newGame.ReleaseDate
        };

        return ToDto(await repository.AddAsync(game));
    }

    public async Task<GameDto?> UpdateAsync(int id, GameDto updated)
    {
        var game = await repository.GetByIdAsync(id);
        if (game is null) return null;

        game.Name = updated.Name;
        game.Genre = updated.Genre;
        game.Price = updated.Price;
        game.ReleaseDate = updated.ReleaseDate;
        await repository.UpdateAsync(game);

        return ToDto(game);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var game = await repository.GetByIdAsync(id);
        if (game is null) return false;

        await repository.DeleteAsync(game);
        return true;
    }

    private static GameDto ToDto(Game g) =>
        new(g.Id, g.Name, g.Genre, g.Price, g.ReleaseDate);
}
