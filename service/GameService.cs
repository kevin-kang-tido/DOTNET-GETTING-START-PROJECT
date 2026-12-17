using GameStore.Api.GameDtos;

namespace GameStore.Api.Service;

public interface IGameService
{
    Task<List<GameDto>> GetAllAsync();
    Task<GameDto?> GetByIdAsync(int id);
    Task<GameDto> CreateAsync(GameDto newGame);
    Task<GameDto?> UpdateAsync(int id, GameDto updated);
    Task<bool> DeleteAsync(int id);
}
