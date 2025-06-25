using AutoMapper;
using vibematch_api.DTOs;
using vibematch_api.Models;

namespace vibematch_api.MappingProfiles;

public class MusicMappingProfile : Profile
{
    public MusicMappingProfile()
    {
        CreateMap<MusicProfile, MusicProfileDto>();
        
        CreateMap<TopArtist, ArtistDto>();
        CreateMap<TopTrack, TrackDto>();
    }
}