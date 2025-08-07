using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities;

public class Departamento
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    public required string Nombre { get; set; }
    
    // 🔹 Relación inversa: un departamento puede tener muchos usuarios
    public virtual ICollection<User> Users { get; set; } = new List<User>();
}