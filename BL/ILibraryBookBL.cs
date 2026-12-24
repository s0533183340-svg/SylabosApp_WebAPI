using System.Collections.Generic;
using Entities;

namespace BL
{
    public interface ILibraryBookBL
    {
        List<LibraryBook> GetAll();
        LibraryBook? GetById(int id);
        void AddNew(LibraryBook book);
        bool Update(int id, LibraryBook book);
        bool Delete(int id);
    }
}