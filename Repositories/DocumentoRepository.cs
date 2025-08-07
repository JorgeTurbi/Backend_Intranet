using AutoMapper;
using BackendIntranet;
using BackendIntranet.Entitties;
using Context;
using DTOS;
using Entities;
using Microsoft.EntityFrameworkCore;
using Services;

namespace Repositories;

public class DocumentoRepository : IDocumento
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;
    public DocumentoRepository(ApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Responsedata<bool>> CrearComunicacion(ComunicacionDto doc)
    {
        try
    {
        var entity = _mapper.Map<Comunicacion>(doc);

        await _context.Comunicaciones.AddAsync(entity);
        await _context.SaveChangesAsync();

        return new Responsedata<bool>
        {
            Success = true,
            Message = "Comunicación guardada correctamente.",
            Data = true
        };
    }
    catch (Exception ex)
    {
        return new Responsedata<bool>
        {
            Success = false,
            Message = $"Error al guardar la comunicación: {ex.Message}",
            Data = false
        };
    }
    }

    public async Task<Responsedata<List<DocumentoVistaDto>>> GetAllDocuments()
    {
        var query = await (from d in _context.Documentos
                           join
                                c in _context.Categorias
                             on d.CategoriaId equals c.Id
                           join
                             dep in _context.Departamentos
                             on d.DepartamentoId equals dep.Id
                           select new DocumentoVistaDto
                           {
                               Id = d.Id,
                               Nombre = d.Nombre,
                               Url = d.Url,
                               Categoria = c.Nombre,
                               Departamento = dep.Nombre

                           }).ToListAsync();
        var total = query.Count();

        return new Responsedata<List<DocumentoVistaDto>>
        {
            Success = total > 0,
            Message = total > 0 ? $"Se encontraron {total} registros" : "No existen registros",
            Data = total > 0 ? query : null
        };

    }

    public Task<Responsedata<List<ComunicacionDto>>> GetListDocumentacion()
    {
        throw new NotImplementedException();
    }

    public async Task<Responsedata<List<ComunicacionDto>>> ListarComunicaciones()
    {
        try
    {
       var comunicaciones = await _context.Comunicaciones
    .OrderByDescending(c => c.Id)
    .ToListAsync();

        var comunicacionesDto = _mapper.Map<List<ComunicacionDto>>(comunicaciones);

        return new Responsedata<List<ComunicacionDto>>
        {
            Success = true,
            Message = "Listado de comunicaciones exitoso.",
            Data = comunicacionesDto
        };
    }
    catch (Exception ex)
    {
        return new Responsedata<List<ComunicacionDto>>
        {
            Success = false,
            Message = $"Error al obtener las comunicaciones: {ex.Message}",
            Data = null!
        };
    }
    }

    public async Task<Responsedata<bool>> UploadDocumento(DocumentoDto doc)
    {
        var response = new Responsedata<bool>();

        try
        {
            if (doc.Documento == null || doc.Documento.Length == 0)
            {
                response.Success = false;
                response.Message = "Archivo no válido.";
                return response;
            }

            // Crear carpeta si no existe
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "UploadedFiles");
            Directory.CreateDirectory(uploadsFolder);

            // Nombre único
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(doc.Documento.FileName);
            var fullPath = Path.Combine(uploadsFolder, fileName);

            // Guardar archivo
            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await doc.Documento.CopyToAsync(stream);
            }

            // Generar URL pública
            var baseUrl = "http://localhost:5101"; // 🔁 cámbialo por tu URL real o léelo desde config
            var fileUrl = $"{baseUrl}/UploadedFiles/{fileName}";

            var nuevoDocumento = new Documento
            {
                Nombre = doc.Nombre,
                Url = fileUrl,
                CategoriaId = doc.CategoriaId,
                DepartamentoId = doc.DepartamentoId,
                UserId = doc.UserId,
                FechaSubida = DateTime.UtcNow
            };

            _context.Documentos.Add(nuevoDocumento);
            await _context.SaveChangesAsync();

            response.Success = true;
            response.Message = "Documento subido correctamente";
            response.Data = true;
        }
        catch (Exception ex)
        {
            response.Success = false;
            response.Message = $"Error al subir documento: {ex.Message}";
        }

        return response;
    }
}