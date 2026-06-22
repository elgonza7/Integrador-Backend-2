using Integrador.Models;
using Microsoft.EntityFrameworkCore;

namespace Integrador.Data;

public class ScoreRepository : IScoreRepository
{
    private readonly AppDbContext _context;

    public ScoreRepository(AppDbContext context)
    {
        _context = context;
    }

    public IEnumerable<Score> GetAllScores()
    {
        try
        {
            return _context.Scores
                .OrderByDescending(score => score.Level)
                .ThenByDescending(score => score.Points)
                .ThenByDescending(score => score.Date)
                .ThenBy(score => score.ScoreId)
                .ToList();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("No se pudieron obtener los puntajes.", ex);
        }
    }

    public Score? GetScoreById(int id)
    {
        if (id <= 0 && id.GetType() == typeof(int))
        {
            throw new ArgumentException("El ID del puntaje debe ser un número positivo o un numero válido.");
        }
        return _context.Scores.Find(id);
    }

    public IEnumerable<Score> GetScoresByPlayerName(string playerName)
    {
        if (string.IsNullOrWhiteSpace(playerName))
        {
            throw new ArgumentException("El nombre del jugador no puede estar vacío.");
        }
        return _context.Scores
            .Where(score => score.PlayerName.Contains(playerName))
            .OrderByDescending(score => score.Level)
            .ThenByDescending(score => score.Points)
            .ThenByDescending(score => score.Date)
            .ThenBy(score => score.ScoreId)
            .ToList();
    }

    public IEnumerable<Score> GetScoresByFaction(string factionName)
    {
        if (string.IsNullOrWhiteSpace(factionName))
        {
            throw new ArgumentException("El nombre de la facción no puede estar vacío.");
        }

        return _context.Scores
            .Where(score => score.Faction.ToLower() == factionName.Trim().ToLower())
            .OrderByDescending(score => score.Level)
            .ThenByDescending(score => score.Points)
            .ThenByDescending(score => score.Date)
            .ThenBy(score => score.ScoreId)
            .ToList();
    }

    public void AddScore(Score score)
    {
        try
        {
            Integrador.Services.ValidationHelpers.ValidateScore(score, _context);
        }
        catch (ArgumentException ex)
        {
            throw new InvalidOperationException($"No se puede agregar el puntaje: {ex.Message}", ex);
        }
        score.ScoreId = GetNextAvailableScoreId();
        _context.Scores.Add(score);
        _context.SaveChanges();
    }

    public async Task AddScoreAsync(Score score)
    {
        bool isNewScore = score.ScoreId == 0 || !ScoreIdExists(score.ScoreId);
        if (isNewScore)
        {
            score.ScoreId = GetNextAvailableScoreId();
        }
        else
        {
            // Si el ScoreId ya existe, se asume que es una actualización
            UpdateScore(score);
            return;
        }
        _context.Scores.Add(score);
        await _context.SaveChangesAsync();
    }

    public void UpdateScore(Score score)
    {
        try
        {
            Integrador.Services.ValidationHelpers.ValidateScore(score, _context);
        }
        catch (ArgumentException ex)
        {
            throw new InvalidOperationException($"No se puede actualizar el puntaje: {ex.Message}", ex);
        }

        _context.Scores.Update(score);
        _context.SaveChanges();
    }

    public void DeleteScore(int id)
    {
        if (id <= 0 && id.GetType() == typeof(int))
        {
            throw new ArgumentException("El ID del puntaje debe ser un número positivo.");
        }
        var score = _context.Scores.Find(id);

        if (score is null)
        {
            throw new ArgumentException("El puntaje no fue encontrado.");
        }

        _context.Scores.Remove(score);
        _context.SaveChanges();

        CompactScoreIds();
    }

    private void ResetSequenceIfTableIsEmpty()
    {
        if (_context.Scores.Any())
        {
            return;
        }

        _context.Database.ExecuteSqlRaw("DELETE FROM sqlite_sequence WHERE name = 'Scores';");
    }

    private int GetNextAvailableScoreId()
    {
        var existingIds = _context.Scores
            .AsNoTracking()
            .OrderBy(score => score.ScoreId)
            .Select(score => score.ScoreId)
            .ToList();

        var candidate = 1;

        foreach (var existingId in existingIds)
        {
            if (existingId == candidate)
            {
                candidate++;
                continue;
            }

            if (existingId > candidate)
            {
                break;
            }
        }

        return candidate;
    }

    private bool ScoreIdExists(int id)
    {
        return _context.Scores.Any(score => score.ScoreId == id);
    }

    private void CompactScoreIds()
    {
        var scores = _context.Scores
            .OrderByDescending(score => score.Level)
            .ThenByDescending(score => score.Points)
            .ThenByDescending(score => score.Date)
            .ThenBy(score => score.ScoreId)
            .ToList();

        if (scores.Count == 0)
        {
            ResetSequenceIfTableIsEmpty();
            return;
        }

        using var transaction = _context.Database.BeginTransaction();

        _context.Scores.RemoveRange(scores);
        _context.SaveChanges();

        _context.ChangeTracker.Clear();

        for (var index = 0; index < scores.Count; index++)
        {
            var score = scores[index];
            score.ScoreId = index + 1;
            _context.Scores.Add(score);
        }

        _context.SaveChanges();
        transaction.Commit();

        ResetSequenceIfTableIsEmpty();
    }
}