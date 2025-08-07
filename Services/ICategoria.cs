using DTOS;


namespace BackendIntranet.Services;

public interface ICategoria
{
    Task<Responsedata<bool>> CrearCategoriaComunacion(CategoriaDTO categoria);
    Task<Responsedata<bool>> CrearCategoriaDocumentacion(CategoriaDTO categoria);
    Task<Responsedata<List<CategoriaDTO>>> ListCategoria();
    Task<Responsedata<List<CategoriaDTO>>> ListCategoriaDocumento();
    Task<Responsedata<bool>> Delete(int Id);

}
