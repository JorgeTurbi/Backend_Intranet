using System.ComponentModel;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AutoMapper;
using BackendIntranet;
using BackendIntranet.Services;
using Context;
using DTOs;
using DTOS;
using Entities;
using Helper;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Repositories;

public class UserRepository : IUser
{
    private readonly ApplicationDbContext _Context;
    private readonly IMapper _Mapper;
    private readonly IConfiguration _config;

    public UserRepository(ApplicationDbContext context, IMapper mapper, IConfiguration config)
    {
        _Context = context;
        _Mapper = mapper;
        _config = config;
    }

    public async Task<Responsedata<UserRegisterDto[]>> GetAll()
    {
        var userList = await _Context.Users.ToListAsync();
        var mapped = userList.Count() > 0 ? _Mapper.Map<UserRegisterDto[]>(userList) : null!;
        return new Responsedata<UserRegisterDto[]>
        {
            Success = userList.Count() > 0 ? true : false,
            Message = userList.Count() > 0 ? $"Se encontraron {userList.Count()} usuarios" : "No existe Usuarios",
            Data = mapped
        };
    }

    public async Task<Responsedata<DepartamentoDto[]>> GetAllDepartamento()
    {
        var list = await _Context.Departamentos.ToListAsync();
        var mapped =list.Count() > 0 ?   _Mapper.Map<DepartamentoDto[]>(list.ToArray()): null;
        return new Responsedata<DepartamentoDto[]>
        {
            Success = list.Count() > 0 ? true : false,
            Message = list.Count() > 0 ? $"Se encontraron {list.Count()} departamentos" : "No hay Registros",
            Data = mapped
        };
    }

    public async Task<Responsedata<UserRegisterDto>> GetbyId(int UserId)
    {
        var user = await _Context.Users.FindAsync(UserId);
        if (user is not null)
        {
            var mapped = _Mapper.Map<UserRegisterDto>(user);
            return new Responsedata<UserRegisterDto>
            {
                Success = true,
                Message = $"Usuario {mapped.Correo} econtrado",
                Data = mapped
            };
        }
        return new Responsedata<UserRegisterDto>
        {
            Success = true,
            Message = $"Usuario no econtrado",
            Data = null!
        };
    }

    public async Task<Responsedata<LoginResponseDto>> Login(LoginDto dto, string? ipAddress, string? userAgent)
    {
        // Buscar al usuario por nombre de usuario (puedes ajustar para buscar también por email, según tus necesidades)
        var user = await _Context.Users.Include(a=>a.Departamento).Where(a => a.Correo == dto.Username).FirstOrDefaultAsync();


        if (user == null)
        {

            return new Responsedata<LoginResponseDto>
            {
                Success = false,
                Message = "El usuario no existe",
                Data = null,
            };
        }

        if (user.IsActive == false)
        {
            return new Responsedata<LoginResponseDto>
            {
                Success = false,
                Message = "Usuario Inactivo",
                Data = null,
            };
        }

        // Verificar la contraseña usando el PasswordHelper
        bool isValidPassword = PasswordHelper.VerifyPassword(user.Password, dto.Password);

        if (!isValidPassword)
        {
            return new Responsedata<LoginResponseDto>
            {
                Success = false,
                Message = "Contraseña incorrecta",
                Data = null,
            };
        }

        // Generar el token JWT
        var tokenData = await GenerateTokenWithSession(user, ipAddress = string.Empty, userAgent = string.Empty);

        // Mapear usuario a UserProfileDto
        var userProfile = _Mapper.Map<ResponseUserDto>(user);




        var loginResponse = new LoginResponseDto
        {
            Token = tokenData.Token,
            ExpiresAt = tokenData.ExpiresAt,
            User = userProfile,

        };

        return new Responsedata<LoginResponseDto>
        {
            Success = true,
            Message = "Login exitoso",
            Data = loginResponse,

        };
    }

    public async Task<Responsedata<bool>> Registro(UserRegisterDto userRegister)
    {
        var cedulaEncrypt = EncryptionHelper.Encrypt(userRegister.Cedula);
        var existsCedula = await _Context.Users.AnyAsync(u => u.CedulaReal == cedulaEncrypt);
        if (existsCedula)
        {
            var nueva = EncryptionHelper.Decrypt(cedulaEncrypt);
            return new Responsedata<bool>
            {
                Success = false,
                Data = false,
                Message = "La cédula ya está registrada.",
            };
        }

        var existsEmail = await _Context.Users.AnyAsync(u => u.Correo == userRegister.Correo);
        if (existsEmail)
        {
            return new Responsedata<bool>
            {
                Success = false,
                Data = false,
                Message = "El correo electrónico ya está registrado.",
            };
        }
     

        // Hash de la contraseña (puedes usar BCrypt u otra lib)
        var passwordHash = PasswordHelper.HashPassword(userRegister.Contrasena);
        userRegister.Contrasena = passwordHash; // Asignar el hash al DTO
        var user = _Mapper.Map<User>(userRegister);

        user.Password = passwordHash;
        user.FechaRegistro = DateTime.UtcNow;
        user.IsActive = true;
        // user.PasswordHash = passwordHash;
        user.Role = "Admin";// Asignar rol basado en UserType

        // Encriptar cédula antes de guardar
        var cedulaReal = userRegister.Cedula;
        var cedulaEncriptada = EncryptionHelper.Encrypt(cedulaReal);

        // Enmascarar para mostrar o guardar en otro campo
        var cedulaMasked = MasckId.MaskCedula(cedulaReal);

        user.Cedula = cedulaMasked;
        user.CedulaReal = cedulaEncriptada;

        await _Context.Users.AddAsync(user);

        try
        {
            await _Context.SaveChangesAsync();
            return new Responsedata<bool>
            {
                Success = true,
                Data = true,
                Message = "Usuario registrado exitosamente.",
            };
        }
        catch (Exception ex)
        {

            return new Responsedata<bool>
            {
                Success = false,
                Data = false,
                Message = ex.Message,
            };
        }
    }


    private async Task<(string Token, DateTime ExpiresAt)> GenerateTokenWithSession(User user, string ip, string userAgent)
    {
        var jwtSettings = _config.GetSection("Jwt");
        var secret = jwtSettings["Key"];

        if (string.IsNullOrEmpty(secret))
            throw new Exception("La clave JWT (Jwt:Key) no está configurada.");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expirationMinutes = double.Parse(jwtSettings["ExpireMinutes"]!);
        var expiresAt = DateTime.UtcNow.AddMinutes(expirationMinutes);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Correo),
            new Claim(ClaimTypes.Email, user.Correo),
            new Claim(ClaimTypes.Role, user.Role!),
        };

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: expiresAt,
            signingCredentials: creds
        );

        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

        // Crear la sesión en la base de datos
        var session = new Session
        {
            UserId = user.Id,
            Token = tokenString,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = expiresAt,
            IsRevoked = false,
            IpAddress = ip,
            UserAgent = userAgent,
        };

        await _Context.Sessions.AddAsync(session);
        await _Context.SaveChangesAsync();

        return (tokenString, expiresAt);
    }
}