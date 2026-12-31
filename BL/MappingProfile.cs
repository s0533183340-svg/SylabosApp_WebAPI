using AutoMapper;
using DTO;
using Entities;

namespace BL
{
    // הגדרת המיפויים של AutoMapper.
    // LibrarySubject לא מופיע כאן כי הוא מומר ידנית ב-LibrarySubjectBL
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // SubjectName נלקח מהנושא המקושר לספר
            CreateMap<LibraryBook, LibraryBookDTO>()
                .ForMember(dto => dto.SubjectName, opt => opt.MapFrom(book =>
                    book.LibrarySubject != null ? book.LibrarySubject.SubjectName : string.Empty));

            // בכיוון ההפוך הקישורים לא מגיעים מה-DTO, והנושא נקבע לפי LibrarySubjectId
            CreateMap<LibraryBookDTO, LibraryBook>()
                .ForMember(book => book.LibrarySubject, opt => opt.Ignore())
                .ForMember(book => book.Chapters, opt => opt.Ignore())
                .ForMember(book => book.Loans, opt => opt.Ignore());

            CreateMap<BookChapter, BookChapterDTO>().ReverseMap();

            // FullName מחושב משם פרטי ושם משפחה
            CreateMap<User, UserDTO>()
                .ForMember(dto => dto.FullName, opt => opt.MapFrom(user =>
                    user.FirstName + " " + user.LastName));
            CreateMap<UserDTO, User>()
                .ForMember(user => user.Loans, opt => opt.Ignore());

            CreateMap<Loan, LoanDTO>().ReverseMap();
            CreateMap<Reservation, ReservationDTO>().ReverseMap();
        }
    }
}
