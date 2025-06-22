using AutoMapper;
using vibematch_api.DTOs;
using vibematch_api.Models;

namespace vibematch_api.MappingProfiles;

public class UserMappingProfile : Profile
{
    public UserMappingProfile()
    {
        CreateMap<UserImage, UserImageDto>();
        CreateMap<User, UserDto>();
        CreateMap<User, UserProfileDto>();
    }
}