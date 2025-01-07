using AutoMapper;
using CRUD.DTO;
using CRUD.Models;

namespace CRUD.Configuration
{
    public class AutoMapperConfig : Profile
    {
        public AutoMapperConfig() {
            CreateMap<User, UserDTO>()
            .ForMember(dest => dest.RoleName, opt => opt.MapFrom(src => src.Role.RoleName));  // Chỉ lấy tên Role
            CreateMap<UserDTO, User>();

            CreateMap<Book, BookDTO>()
                 .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.CategoryName))  // Ánh xạ CategoryName
                 .ForMember(dest => dest.SubjectName, opt => opt.MapFrom(src => src.Subject.SubjectName))  // Ánh xạ SubjectName
                 .ForMember(dest => dest.LibraryName, opt => opt.MapFrom(src => src.LibraryNavigation.Name)) // Ánh xạ LibraryName
                 .ForMember(dest => dest.StorageName, opt => opt.MapFrom(src => src.StorageNavigation.Name)); // Ánh xạ StorageName
          
            CreateMap<Subject, SubjectDTO>()
               .ForMember(dest => dest.SubjectId, opt => opt.MapFrom(src => src.SubjectId))
               .ForMember(dest => dest.SubjectCode, opt => opt.MapFrom(src => src.SubjectCode))
               .ForMember(dest => dest.SubjectName, opt => opt.MapFrom(src => src.SubjectName));

            // SubjectDTO to Subject
            CreateMap<SubjectDTO, Subject>()
                .ForMember(dest => dest.SubjectId, opt => opt.MapFrom(src => src.SubjectId))
                .ForMember(dest => dest.SubjectCode, opt => opt.MapFrom(src => src.SubjectCode))
                .ForMember(dest => dest.SubjectName, opt => opt.MapFrom(src => src.SubjectName));
            // Map StorageDTO to Storage
            CreateMap<StorageDTO, Storage>()
                .ForMember(dest => dest.Library, opt => opt.Ignore()); // Ignore navigation properties

            // Optionally, map Storage to StorageDTO
            CreateMap<Storage, StorageDTO>()
                .ForMember(dest => dest.LibraryName, opt => opt.MapFrom(src => src.Library.Name)); // Assuming Library has a Name property
        }
    }
}
