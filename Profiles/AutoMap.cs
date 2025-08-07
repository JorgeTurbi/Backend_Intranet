using AutoMapper;
using BackendIntranet.Entitties;
using DTOs;
using DTOS;
using Entities;

namespace Profiles;

public class AutoMap: Profile
{
    public AutoMap()
    {
        CreateMap<UserRegisterDto, User>().ReverseMap();
        // Session <-> SessionDto
        CreateMap<Session, SessionDto>().ReverseMap();
        CreateMap<User, ResponseUserDto>().ReverseMap();
        CreateMap<User, ResponseUserDto>()
           .ForMember(dest => dest.Cedula, opt => opt.MapFrom(src => src.Cedula))
           .ForMember(dest => dest.DepartamentoNombre, opt => opt.MapFrom(src => src.Departamento != null ? src.Departamento.Nombre : string.Empty)).ReverseMap();

        CreateMap<DepartamentoDto, Departamento>().ReverseMap();

        CreateMap<CategoriaDTO, Categoria>().ReverseMap();
        CreateMap<DocumentoDto, Documento>().ReverseMap();

            CreateMap<ComunicacionDto, Comunicacion>().ReverseMap();

    }
}