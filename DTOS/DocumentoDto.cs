using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DTOS;

public class DocumentoDto
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    public required int UserId { get; set; } 


    public required string Nombre { get; set; } = string.Empty;


    public required int CategoriaId { get; set; }


    public required int DepartamentoId { get; set; }


    public required IFormFile Documento { get; set; } = null!;

}