using AutoMapper;
using ProductManagement.Models;

namespace ProductManagement.Mappings
{
        public class MappingProfile : Profile
        {
            public MappingProfile()
            {
                CreateMap<User, UserDTO>(); //Map from User Object to USerDTO Object
            }
        }
}
