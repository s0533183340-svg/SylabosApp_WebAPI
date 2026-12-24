using System.Collections.Generic;
using Entities;

namespace DAL
{
    public interface ILibraryBookDAL
    {
        List<LibraryBook> GetAll();
        LibraryBook? GetById(int id);
        void AddNew(LibraryBook book);
        bool Update(int id, LibraryBook updatedBook);
        bool Delete(int id);
    }
}