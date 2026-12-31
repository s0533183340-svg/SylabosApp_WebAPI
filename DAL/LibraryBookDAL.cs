using System.Collections.Generic;
using System.Linq;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace DAL
{
    public class LibraryBookDAL:ILibraryBookDAL
    {
        public List<LibraryBook> GetAll()
        {
            using var db = new LibraryContext();
            return db.LibraryBooks.Include(b => b.LibrarySubject).ToList();
        }

        public LibraryBook? GetById(int id)
        {
            using var db = new LibraryContext();
            return db.LibraryBooks.Include(b => b.LibrarySubject).FirstOrDefault(b => b.Id == id);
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

            // מחיקת ההשאלות וההזמנות של הספר, כדי שלא יישארו רשומות יתומות
            db.Loans.RemoveRange(db.Loans.Where(l => l.LibraryBookId == id));
            db.Reservations.RemoveRange(db.Reservations.Where(r => r.LibraryBookId == id));

            db.LibraryBooks.Remove(existing);
            db.SaveChanges();
            return true;
        }
    }
}