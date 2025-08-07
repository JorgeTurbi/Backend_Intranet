using BackendIntranet.Services;
using DTOS;
using Microsoft.AspNetCore.Mvc;

namespace BackendIntranet.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriaController : ControllerBase
{
    private readonly ICategoria _categoriaRepository;

    public CategoriaController(ICategoria categoriaRepository)
    {
        _categoriaRepository = categoriaRepository;
    }

    /// <summary>
    /// Crear categoría de comunicación
    /// </summary>
    [HttpPost("crear-comunicacion")]
    public async Task<IActionResult> CrearCategoriaComunicacion([FromBody] CategoriaDTO dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre))
            return BadRequest(new { success = false, message = "El nombre de la categoría es obligatorio." });

        var result = await _categoriaRepository.CrearCategoriaComunacion(dto);

        if (!result.Success)
            return Conflict(result); // 409 cuando ya existe

        return Ok(result);
    }

    /// <summary>
    /// Crear categoría de documentación
    /// </summary>
    [HttpPost("crear-documentacion")]
    public async Task<IActionResult> CrearCategoriaDocumentacion([FromBody] CategoriaDTO dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre))
            return BadRequest(new { success = false, message = "El nombre de la categoría es obligatorio." });

        var result = await _categoriaRepository.CrearCategoriaDocumentacion(dto);

        if (!result.Success)
            return Conflict(result); // 409 cuando ya existe

        return Ok(result);
    }

    /// <summary>
    /// Listar categorías de comunicación
    /// </summary>
    [HttpGet("Listar")]
    public async Task<IActionResult> Listar()
    {
        var result = await _categoriaRepository.ListCategoria();
        return Ok(result);
    }

    /// <summary>
    /// Listar categorías de documentación
    /// </summary>
    [HttpGet("listar-documentacion")]
    public async Task<IActionResult> ListarCategoriasDocumentacion()
    {
        var result = await _categoriaRepository.ListCategoriaDocumento();
        return Ok(result);
    }
    [HttpDelete("DeleteCategoria")]
    public async Task<IActionResult> DeleteCategoria( [FromQuery] int id)
    {
        var result = await _categoriaRepository.Delete(id);

        if (!result.Success)
            return NotFound(result);

        return Ok(result);
    }
}
