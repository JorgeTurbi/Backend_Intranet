using BackendIntranet;
using DTOS;

namespace Services;

public interface IDocumento
{
    Task<Responsedata<bool>> UploadDocumento(DocumentoDto doc);
    Task<Responsedata<List<DocumentoVistaDto>>> GetAllDocuments();
    Task<Responsedata<bool>> CrearComunicacion(ComunicacionDto doc);
    Task<Responsedata<List<ComunicacionDto>>> GetListDocumentacion();
        Task<Responsedata<List<ComunicacionDto>>> ListarComunicaciones();

}