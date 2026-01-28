using AutoMapper;
using ApiCliente.DTOs;
using ApiCliente.Models;

namespace ApiCliente.Profiles;

public class ClienteMappingProfile : Profile
{
    public ClienteMappingProfile()
    {
        CreateMap<ClienteDto, Cliente>();
        CreateMap<Cliente, ClienteResponseDto>();
    }
}
