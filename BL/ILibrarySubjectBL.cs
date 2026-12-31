using System.Collections.Generic;
using DTO;

namespace BL
{
    public interface ILibrarySubjectBL
    {
        List<LibrarySubjectDTO> GetAll();
        LibrarySubjectDTO? GetById(int id);
        LibrarySubjectDTO AddNew(LibrarySubjectDTO subject);
        void Update(LibrarySubjectDTO subject);
        void Delete(int id);
    }
}
