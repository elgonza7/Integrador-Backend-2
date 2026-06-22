using Integrador.Models;
using System.Threading.Tasks;

namespace Integrador.Data;

public interface IScoreRepository
{
    IEnumerable<Score> GetAllScores();
    Score? GetScoreById(int id);
    IEnumerable<Score> GetScoresByPlayerName(string playerName);
    IEnumerable<Score> GetScoresByFaction(string factionName);
    void AddScore(Score score);
    Task AddScoreAsync(Score score);
    void UpdateScore(Score score);
    void DeleteScore(int id);
}