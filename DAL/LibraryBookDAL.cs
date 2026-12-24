using System.Collections.Generic;
using System.Linq;
using Entities;

namespace DAL
{
    public class LibraryBookDAL:ILibraryBookDAL
    {
        public List<LibraryBook> GetAll()
        {
            using var db = new LibraryContext();
            return db.LibraryBooks.ToList();
        }

        public LibraryBook? GetById(int id)
        {
            using var db = new LibraryContext();
            return db.LibraryBooks.FirstOrDefault(b => b.Id == id);
        }

        public void AddNew(LibraryBook book)
        {
            using var db = new LibraryContext();
            db.LibraryBooks.Add(book);
            db.SaveChanges();
        }

        public bool Update(int id, LibraryBook updatedBook)
        {
            using var db = new LibraryContext();
            var existing = db.LibraryBooks.FirstOrDefault(b => b.Id == id);
            if (existing == null) return false;

            existing.Title = updatedBook.Title;
            existing.Author = updatedBook.Author;
            existing.PageCont = updatedBook.PageCont;
            existing.Notes = updatedBook.Notes;
            existing.LibrarySubjectId = updatedBook.LibrarySubjectId;

            db.SaveChanges();
            return true;
        }

        public bool Delete(int id)
        {
            using var db = new LibraryContext();
            var existing = db.LibraryBooks.FirstOrDefault(b => b.Id == id);
            if (existing == null) return false;

            db.LibraryBooks.Remove(existing);
            db.SaveChanges();
            return true;
        }
    }
}