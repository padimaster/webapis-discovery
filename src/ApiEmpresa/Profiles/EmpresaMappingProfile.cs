using AutoMapper;
using ApiEmpresa.DTOs;
using ApiEmpresa.Models;

namespace ApiEmpresa.Profiles;

public class EmpresaMappingProfile : Profile
{
    public EmpresaMappingProfile()
    {
        CreateMap<EmpresaDto, Empresa>();
        CreateMap<Empresa, EmpresaResponseDto>();
    }
}
