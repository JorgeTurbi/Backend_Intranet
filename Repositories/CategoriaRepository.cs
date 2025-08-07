using AutoMapper;
using BackendIntranet;
using BackendIntranet.Services;
using Context;
using DTOS;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace Repositories;

public class CategoriaRepository : ICategoria
{
    private readonly ApplicationDbContext _Context;
    private readonly IMapper _Mapper;
 
    public CategoriaRepository(ApplicationDbContext context, IMapper mapper)
    {
        _Context = context;
        _Mapper = mapper;
      
    }

    public async Task<Responsedata<bool>> CrearCategoriaComunacion(CategoriaDTO categoria)
    {
        var response = new Responsedata<bool>();

        // Validar si ya existe una categoría con el mismo nombre y tipo "Comunicacion"
        bool existe = await _Context.Categorias
            .AnyAsync(x => x.Nombre.ToLower() == categoria.Nombre.ToLower()
                        && x.Tipo == "Comunicacion");

        if (existe)
        {
            response.Success = false;
            response.Message = "La categoría de comunicación ya existe.";
            response.Data = false;
            return response;
        }

        // Mapear y guardar
        var entidad = _Mapper.Map<Categoria>(categoria);
        entidad.Tipo = "Comunicacion";
        entidad.CreatedAt = DateTime.UtcNow;


        _Context.Categorias.Add(entidad);
        await _Context.SaveChangesAsync();

        response.Success = true;
        response.Message = "Categoría de comunicación creada correctamente.";
        response.Data = true;
        return response;
    }

    public async Task<Responsedata<bool>> CrearCategoriaDocumentacion(CategoriaDTO categoria)
    {
        var response = new Responsedata<bool>();

        bool existe = await _Context.Categorias
            .AnyAsync(x => x.Nombre.ToLower() == categoria.Nombre.ToLower()
                        && x.Tipo == "Documento");

        if (existe)
        {
            response.Success = false;
            response.Message = "La categoría de documentación ya existe.";
            response.Data = false;
            return response;
        }

        var entidad = _Mapper.Map<Categoria>(categoria);
        entidad.Tipo = "Documento";
        entidad.CreatedAt = DateTime.UtcNow;

        _Context.Categorias.Add(entidad);
        await _Context.SaveChangesAsync();

        response.Success = true;
        response.Message = "Categoría de documentación creada correctamente.";
        response.Data = true;
        return response;
    }

    public async Task<Responsedata<bool>> Delete(int Id)
    {
        var response = new Responsedata<bool>();

    try
    {
        // Buscar la categoría por Id
        var categoria = await _Context.Categorias.FindAsync(Id);

        if (categoria == null)
        {
            response.Success = false;
            response.Message = "La categoría no existe.";
            response.Data = false;
            return response;
        }

        // Eliminar la categoría
        _Context.Categorias.Remove(categoria);
        await _Context.SaveChangesAsync();

        response.Success = true;
        response.Message = "Categoría eliminada correctamente.";
        response.Data = true;
    }
    catch (Exception ex)
    {
        response.Success = false;
        response.Message = $"Error al eliminar la categoría: {ex.Message}";
        response.Data = false;
    }

    return response;
    }

    public async Task<Responsedata<List<CategoriaDTO>>> ListCategoria()
    {
        var response = new Responsedata<List<CategoriaDTO>>();

        var categorias = await _Context.Categorias           
            .ToListAsync();

        response.Success = true;
        response.Data = _Mapper.Map<List<CategoriaDTO>>(categorias);
        response.Message = response.Data.Count > 0
            ? $"{categorias.Count()}Categorías encontradas."
            : "No hay categorías registradas.";

        return response;
    }

    public async Task<Responsedata<List<CategoriaDTO>>> ListCategoriaDocumento()
    {
        var response = new Responsedata<List<CategoriaDTO>>();

        var categorias = await _Context.Categorias
            .Where(x => x.Tipo == "Documento")
            .ToListAsync();

        response.Success = true;
        response.Data = _Mapper.Map<List<CategoriaDTO>>(categorias);
        response.Message = response.Data.Count > 0
            ? "Categorías de documentación encontradas."
            : "No hay categorías de documentación registradas.";

        return response;
    }
}