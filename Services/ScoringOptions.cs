namespace Integrador.Services;

public class ScoringOptions
{
    public double MultiplicadorIncrement { get; set; } = 0.15;
    public int BonusThreshold { get; set; } = 1000;
    public int BonusAmount { get; set; } = 250;
    public int PointsPerLevel { get; set; } = 10;
}
