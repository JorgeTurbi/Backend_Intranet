using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities;

public class Documento
{
      [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public int CategoriaId { get; set; }
    public int DepartamentoId { get; set; }
    public int UserId { get; set; } 
    public DateTime FechaSubida { get; set; } = DateTime.UtcNow;

    public virtual User User { get; set; } = null!;

}