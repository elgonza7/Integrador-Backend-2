using System.ComponentModel.DataAnnotations;

namespace Integrador.Models;

public class Score
{
    public int ScoreId { get; set; }
    //es te modelo sirve para validar los datos que se reciben del cliente, y para mapear con la base de datos
    [Required(ErrorMessage = "El nombre del jugador es obligatorio")]
    [StringLength(50, ErrorMessage = "El nombre del jugador no puede tener más de 50 caracteres")]
    [Display(Name = "Nombre del Jugador")]
    public string PlayerName { get; set; } = string.Empty;

    [Range(0, int.MaxValue, ErrorMessage = "Los puntos deben ser cero o mayores")]
    [Display(Name = "Puntos")]
    public int Points { get; set; } = 0;

    [Range(1, int.MaxValue, ErrorMessage = "El nivel debe ser uno o mayor")]
    [Display(Name = "Nivel")]
    public int Level { get; set; } = 1;

    [Required(ErrorMessage = "La facción del jugador es obligatoria")]
    [StringLength(50, ErrorMessage = "El nombre de la facción no puede tener más de 50 caracteres")]
    [Display(Name = "Facción")]
    public string Faction { get; set; } = string.Empty;

    [Display(Name = "Fecha")]
    public DateTime Date { get; set; } = DateTime.Now;
}