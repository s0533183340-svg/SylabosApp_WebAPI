using System.Collections.Generic;
using DTO;

namespace BL
{
    public interface ILibraryBookBL
    {
        List<LibraryBookDTO> GetAll();
        LibraryBookDTO? GetById(int id);
        LibraryBookDTO AddNew(LibraryBookDTO book);
        bool Update(int id, LibraryBookDTO book);
        bool Delete(int id);
    }
}
