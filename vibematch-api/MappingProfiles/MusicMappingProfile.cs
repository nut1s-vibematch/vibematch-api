using AutoMapper;
using vibematch_api.DTOs;
using vibematch_api.Models;

namespace vibematch_api.MappingProfiles;

public class MusicMappingProfile : Profile
{
    public MusicMappingProfile()
    {
        CreateMap<Image, ImageDto>();

        CreateMap<Artist, ArtistDto>();

        CreateMap<Track, TrackDto>()
            .ForMember(dest => dest.ArtistNames, opt => opt.MapFrom(
                src => src.Artists.Select(a => a.Name).ToList()
            ));

        CreateMap<MusicProfile, MusicProfileDto>()
            .ForMember(dest => dest.Genres, opt => opt.MapFrom(
                src => src.Genres.Select(g => g.Name).ToList()
            ));
    }
}