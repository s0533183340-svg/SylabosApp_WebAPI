global using Entities;
using DAL;
using System.Collections.Generic;

namespace BL
{
    public class LibraryBookBL
    {
        private readonly LibraryBookDAL _dal = new();

        public List<LibraryBook> GetAll() => _dal.GetAll();
        public LibraryBook? GetById(int id) => _dal.GetById(id);
        public void AddNew(LibraryBook book) => _dal.AddNew(book);
        public bool Update(int id, LibraryBook book) => _dal.Update(id, book);
        public bool Delete(int id) => _dal.Delete(id);
    }
}