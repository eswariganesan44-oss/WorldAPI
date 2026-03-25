using AutoMapper;
using WorldAPI.DTO.Country;
using WorldAPI.DTO.States;
using WorldAPI.DTO.Student;
using WorldAPI.Model;

namespace WorldAPI.Common
{
    public class MappingProfile : Profile
    {
        //constructor
        public MappingProfile()
        {
            //source , destination
            CreateMap<Country, CreateCountryDto>().ReverseMap();
            CreateMap<Country, GetCountryDto>().ReverseMap();
            CreateMap<Country, UpdateCountryDto>().ReverseMap();

            CreateMap<States, StatesDto>().ReverseMap();
            CreateMap<States, CreateStatesDto>().ReverseMap();
            CreateMap<States, UpdateStatesDto>().ReverseMap();

            CreateMap<Student, CreateStudentDto>().ReverseMap();
            CreateMap<Student, GetStudentDto>().ReverseMap();
            CreateMap<Student, UpdateStudentDto>().ReverseMap();
        }
    }
}
