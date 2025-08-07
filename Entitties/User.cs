using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities;

public class User
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }  // Clave primaria

    [Required, MaxLength(100)]
    public string Nombres { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Apellidos { get; set; } = string.Empty;
    public string? Role { get; set; }
    public bool IsActive { get; set; }

    [Required, MaxLength(11)]
    public string Cedula { get; set; } = string.Empty;

    public required string CedulaReal { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(150)]
    public string Correo { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty; // Aquí se guarda encriptada

    [Required, MaxLength(100)]
    public int DepartamentoId { get; set; }

    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
    // 🔹 Propiedad de navegación
    public virtual Departamento? Departamento { get; set; }
    public virtual ICollection<Documento>? Documentos { get; set; }

}