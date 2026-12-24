using System.Collections.Generic;
using Entities;

namespace BL
{
    public interface ILibrarySubjectBL
    {
        List<LibrarySubject> GetAll();
        LibrarySubject GetById(int id);
        void AddNew(LibrarySubject subject);
        void Update(LibrarySubject subject);
        void Delete(int id);
    }
}