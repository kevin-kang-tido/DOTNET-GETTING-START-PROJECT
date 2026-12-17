using GameStore.Api.Data;
using GameStore.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Repository;

public interface IGameRepository
{
    Task<List<Game>> GetAllAsync();
    Task<Game?> GetByIdAsync(int id);
    Task<Game> AddAsync(Game game);
    Task UpdateAsync(Game game);
    Task DeleteAsync(Game game);
}

public class GameRepository(GameStoreContext db) : IGameRepository
{
    public Task<List<Game>> GetAllAsync() =>
        db.Games.AsNoTracking().OrderBy(g => g.Id).ToListAsync();

    public async Task<Game?> GetByIdAsync(int id) =>
        await db.Games.FindAsync(id);

    public async Task<Game> AddAsync(Game game)
    {
        db.Games.Add(game);
        await db.SaveChangesAsync();
        return game;
    }

    public Task UpdateAsync(Game game) => db.SaveChangesAsync();

    public async Task DeleteAsync(Game game)
    {
        db.Games.Remove(game);
        await db.SaveChangesAsync();
    }
}
