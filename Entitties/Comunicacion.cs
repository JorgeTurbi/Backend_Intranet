
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BackendIntranet.Entitties;

public class Comunicacion
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; }= string.Empty;
    public string Category { get; set; }= string.Empty;
    public string Author { get; set; }= string.Empty;
    public DateTime Date { get; set; }
    public string image { get; set; }= string.Empty;

}

