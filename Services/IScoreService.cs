using Integrador.Models;

namespace Integrador.Services;

public interface IScoreService
{
    IEnumerable<Score> GetAllScores();
    Score? GetScoreById(int id);
    IEnumerable<Score> GetScoresByFaction(string factionName);
    void AddScore(Score score);
    Task AddScoreAsync(Score score);
    bool UpdateScore(int id, Score score);
    bool DeleteScore(int id);
    void ValidateScore(Score score);
}