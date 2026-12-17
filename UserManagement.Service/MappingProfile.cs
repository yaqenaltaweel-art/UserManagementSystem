using AutoMapper;
using UserManagement.Data.Models;
using UserManagement.Service.DTOs;
namespace UserManagement.Service;
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<User, UserDto>();
        CreateMap<Role, ItemDto>();
        CreateMap<Permission, ItemDto>();
    }
}
