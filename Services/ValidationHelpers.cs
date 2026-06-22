using Integrador.Models;
using Integrador.Data;

namespace Integrador.Services;

public static class ValidationHelpers
{
    public static void ValidateScore(Score score, AppDbContext? context)
    {
        if (string.IsNullOrWhiteSpace(score.PlayerName))
        {
            throw new ArgumentException("El nombre del jugador es obligatorio.");
        }

        if (score.PlayerName.Length > 50)
        {
            throw new ArgumentException("El nombre del jugador no puede tener más de 50 caracteres.");
        }

        if (string.IsNullOrWhiteSpace(score.Faction))
        {
            throw new ArgumentException("La facción del jugador es obligatoria.");
        }

        if (score.Faction.Length > 50)
        {
            throw new ArgumentException("El nombre de la facción no puede tener más de 50 caracteres.");
        }

        if (score.Points < 0)
        {
            throw new ArgumentException("Los puntos deben ser cero o mayores.");
        }

        if (score.Level < 1)
        {
            throw new ArgumentException("El nivel debe ser uno o mayor.");
        }

    }
}
