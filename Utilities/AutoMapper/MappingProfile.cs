using AutoMapper;
using Entities.DTOs;
using Entities.Models;

namespace ProductApi.Utilities.AutoMapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<BookDto, Book>().ReverseMap();
            CreateMap<BookDtoForUpdate, Book>().ReverseMap();
            CreateMap<UserForRegistrationDto, User>().ReverseMap();
        }
    }
}
