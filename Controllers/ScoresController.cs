using Integrador.Models;
using Integrador.Services;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;

namespace Integrador.Controllers;

[ApiController]
[Route("api/[controller]")]
//a la api la llama el front, el front hace la peticion a la api, la api llama al servicio, 
//el servicio llama al repositorio, el repositorio hace la consulta a la base de datos y devuelve el resultado al servicio, el servicio devuelve el resultado a la api y la api devuelve el resultado al front
public class ScoresController : ControllerBase
{
    //inyeccion de dependencias, el controlador depende del servicio, el servicio depende del repositorio, el repositorio depende del contexto de la base de datos
    private readonly IScoreService _scoreService;
    private readonly ILogger<ScoresController> _logger;

    public ScoresController(IScoreService scoreService, ILogger<ScoresController> logger)
    {
        _scoreService = scoreService;
        _logger = logger;
    }

    [HttpGet] // get pa todas
    public ActionResult<IEnumerable<Score>> GetAllScores()
    {
        try
        {
            var scores = _scoreService.GetAllScores();
            return Ok(scores);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener los puntajes.");
            return StatusCode(StatusCodes.Status500InternalServerError, 
                new { error = "Ocurrió un error al obtener los puntajes.", details = ex.Message });
        }
    }

    //GET GREMIO
    [HttpGet("faction/{factionName}")]
    public ActionResult<IEnumerable<Score>> GetScoresByFaction(string factionName)
    {
        if (string.IsNullOrWhiteSpace(factionName))
        {
            return BadRequest(new { error = "El nombre de la facción es obligatorio." });
        }

        try
        {
            var scores = _scoreService.GetScoresByFaction(factionName.Trim());
            return Ok(scores);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error al obtener los puntajes de la facción '{factionName}'.");
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { error = $"Ocurrió un error al obtener los puntajes de la facción '{factionName}'.", details = ex.Message });
        }
    }

    [HttpGet("{id:int}")]//get por el id
    public ActionResult<Score> GetScoreById(int id)
    {
        try
        {
            var score = _scoreService.GetScoreById(id);
            return score is null ? NotFound() : Ok(score);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error al obtener el puntaje con ID {id}.");
            return StatusCode(StatusCodes.Status500InternalServerError, 
                new { error = $"Ocurrió un error al obtener el puntaje con ID {id}.", details = ex.Message });
        }
        //var score = _scoreService.GetScoreById(id);
        //return score is null ? NotFound() : Ok(score);
    }

    [HttpPost]//post
    public async Task<ActionResult<Score>> AddScore([FromBody] Score score)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        try
        {
            // usar la versión asíncrona si está disponible
            if (_scoreService is not null)
            {
                await _scoreService.AddScoreAsync(score);
                return CreatedAtAction(nameof(GetScoreById), new { id = score.ScoreId }, score);
            }

            // fallback sincrónico
            _scoreService.AddScore(score);
            return CreatedAtAction(nameof(GetScoreById), new { id = score.ScoreId }, score);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPut("{id:int}")]//put actualiza todo
    public IActionResult UpdateScore(int id, [FromBody] Score score)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        score.ScoreId = id;

        try
        {
            var updated = _scoreService.UpdateScore(id, score);
            return updated ? NoContent() : NotFound();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPatch("{id:int}")]
    // patch para actualizar parcialmente un score, por ejemplo solo los puntos o solo el nivel, sin necesidad de enviar todo el objeto
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public IActionResult PatchScore(int id, [FromBody] JsonPatchDocument<Score> patchDoc)
    {
        if (patchDoc is null)
        {
            return BadRequest(new { error = "Patch document is required." });
        }

        var existing = _scoreService.GetScoreById(id);
        if (existing is null)
        {
            return NotFound();
        }

        patchDoc.ApplyTo(existing, ModelState);
        if (!ModelState.IsValid)
        {
            try
            {
                _scoreService.ValidateScore(existing);
            }
            catch (ArgumentException ex)
            {
                _logger?.LogWarning(ex, "Validación fallida al aplicar patch");
                return BadRequest(new { error = ex.Message });
            }
            return ValidationProblem(ModelState);
        }

        try
        {
            var updated = _scoreService.UpdateScore(id, existing);
            return updated ? NoContent() : NotFound();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpDelete("{id:int}")] //deelete
    public IActionResult DeleteScore(int id)
    {
        if (id <= 0 && id.GetType() == typeof(int))
        {
            return BadRequest(new { error = "El ID del puntaje debe ser un número positivo." });
        }
        try
        {
                var deleted = _scoreService.DeleteScore(id);
                deleted = deleted && _scoreService.GetScoreById(id) is null; // Verificar que realmente se eliminó
                return deleted ? NoContent() : NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error al eliminar el puntaje con ID {id}.");
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    new { error = $"Ocurrió un error al eliminar el puntaje con ID {id}.", details = ex.Message });
        }
        //var deleted = _scoreService.DeleteScore(id);
        //return deleted ? NoContent() : NotFound();
    }
}