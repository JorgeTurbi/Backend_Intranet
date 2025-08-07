namespace DTOS;

public class UserRegisterDto
{
    public  string Nombres { get; set; } = string.Empty;
    public  string Apellidos { get; set; } = string.Empty;  
    public  string Cedula { get; set; } = string.Empty;
   
    public  string Correo { get; set; } = string.Empty;  
    public  string Contrasena { get; set; } = string.Empty;    

    public  int DepartamentoId { get; set; }
        

}