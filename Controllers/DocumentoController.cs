using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DTOS;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace BackendIntranet.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentoController : ControllerBase
    {
        private readonly IDocumento _doc;
        public DocumentoController(IDocumento doc)
        {
            _doc = doc;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload([FromForm] DocumentoDto dto)
        {
            var result = await _doc.UploadDocumento(dto);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("GetAllDocuments")]
        public async Task<ActionResult<Responsedata<List<DocumentoVistaDto>>>> GetAllDocuments()
        {

            return Ok(await _doc.GetAllDocuments());
        }

        [HttpPost("CrearComunicacion")]
        public async Task<IActionResult> CrearComunicacion([FromBody] ComunicacionDto dto)
        {
            var result = await _doc.CrearComunicacion(dto);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpGet("ListarComunicaciones")]
        public async Task<IActionResult> ListarComunicaciones()
        {
            var result = await _doc.ListarComunicaciones();

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }
    }
}