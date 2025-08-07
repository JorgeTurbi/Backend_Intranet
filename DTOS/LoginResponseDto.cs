using DTOS;

namespace DTOs;

public class LoginResponseDto
{
    public required string Token { get; set; }
    public required DateTime ExpiresAt { get; set; }
    public required ResponseUserDto User { get; set; }
 
}
