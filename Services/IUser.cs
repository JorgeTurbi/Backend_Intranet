using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DTOs;
using DTOS;

namespace BackendIntranet.Services
{
    public interface IUser
    {
        Task<Responsedata<bool>> Registro(UserRegisterDto userRegister);
        Task<Responsedata<LoginResponseDto>> Login(LoginDto user, string? ipAddress, string? userAgent);
        Task<Responsedata<UserRegisterDto[]>> GetAll();
        Task<Responsedata<UserRegisterDto>> GetbyId(int UserId);
        Task<Responsedata<DepartamentoDto[]>> GetAllDepartamento();

    }
}