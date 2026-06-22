using Integrador.Data;
using Integrador.Models;

namespace Integrador.Services;

public class ScoreService : IScoreService
{
    private readonly IScoreRepository _repository;
    private readonly ScoringOptions _options;

    public ScoreService(IScoreRepository repository, Microsoft.Extensions.Options.IOptions<ScoringOptions> options)
    {
        _repository = repository;
        _options = options?.Value ?? new ScoringOptions();
    }

    public IEnumerable<Score> GetAllScores()
    {
        try
        {
            return _repository.GetAllScores();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("No se pudieron obtener los puntajes.", ex);
        }
    }

    public Score? GetScoreById(int id)
    {
        if (id <= 0)
        {
            return null; 
        }
        return _repository.GetScoreById(id);
    }

    public IEnumerable<Score> GetScoresByFaction(string factionName)
    {
        if (string.IsNullOrWhiteSpace(factionName))
        {
            return Enumerable.Empty<Score>();
        }

        return _repository.GetScoresByFaction(factionName.Trim());
    }

    public void AddScore(Score score)
    {
        if (score is null)
        {
            throw new ArgumentNullException(nameof(score), "El puntaje no puede ser nulo.");
        }

        ValidateScore(score);
        score.Date = score.Date == default ? DateTime.Now : score.Date;
        _repository.AddScore(score);
    }
    public async Task AddScoreAsync(Score score)
    {
        if(score.GetType() != typeof(Score) || score is null)
        {
            throw new ArgumentException("El objeto proporcionado no es un puntaje válido.");
        }
        ValidateScore(score);
        double multiplicadorDificultad = 1.0 + ((score.Level - 1) * _options.MultiplicadorIncrement);
        int bonus = score.Points >= _options.BonusThreshold ? _options.BonusAmount : 0;
        score.Points = (int)Math.Round(score.Points * multiplicadorDificultad) + bonus;
        // subida de nivel progresiva por nivel que cada nivel requiere más puntos q son 10
        ApplyProgressiveLevelUps(score);
        score.Date = score.Date == default ? DateTime.Now : score.Date;
        await _repository.AddScoreAsync(score);
    }

    public bool UpdateScore(int id, Score score)
    {
        if (id <= 0)
        {
            return false;
        }

        ValidateScore(score);

        var existingScore = _repository.GetScoreById(id);
        if (existingScore is null)
        {
            return false;
        }

        existingScore.PlayerName = score.PlayerName;
        existingScore.Faction = score.Faction;

        // Si cambian puntos, aplicar regla de subida de nivel progresiva.
        existingScore.Points = score.Points;
        ApplyProgressiveLevelUps(existingScore);

        // Si cliente cambió nivel explícitamente a un valor mayor, respetarlo.
        if (score.Level > existingScore.Level)
        {
            existingScore.Level = score.Level;
        }

        existingScore.Date = score.Date == default ? existingScore.Date : score.Date;

        _repository.UpdateScore(existingScore);
        return true;
    }

    public bool DeleteScore(int id)
    {
        var existingScore = _repository.GetScoreById(id);
        if (existingScore is null)
        {
            return false;
        }

        _repository.DeleteScore(id);
        return true;
    }

    private static void ApplyProgressiveLevelUps(Score score)
    {
        while (score.Points >= score.Level * 10)
        {
            score.Points -= score.Level * 10;
            score.Level += 1;
        }
    }

    public void ValidateScore(Score score)
    {
        if (string.IsNullOrWhiteSpace(score.PlayerName))
        {
            throw new ArgumentException("El nombre del jugador es obligatorio.");
        }

        if (score.PlayerName.Length > 50)
        {
            throw new ArgumentException("El nombre del jugador no puede tener más de 50 caracteres.");
        }

        if (score.Points < 0)
        {
            throw new ArgumentException("Los puntos deben ser cero o mayores.");
        }

        if (score.Level < 1)
        {
            throw new ArgumentException("El nivel debe ser uno o mayor.");
        }

        if (string.IsNullOrWhiteSpace(score.Faction))
        {
            throw new ArgumentException("La facción del jugador es obligatoria.");
        }

        if (score.Faction.Length > 50)
        {
            throw new ArgumentException("El nombre de la facción no puede tener más de 50 caracteres.");
        }
    }
}
