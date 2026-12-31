using System.Collections.Generic;
using System.Linq;
using Entities;

namespace DAL
{
    public class UserDAL : IUserDAL
    {
        public List<User> GetAll()
        {
            using var db = new LibraryContext();
            return db.Users.ToList();
        }

        public User? GetById(int id)
        {
            using var db = new LibraryContext();
            return db.Users.FirstOrDefault(x => x.Id == id);
        }

        public void AddNew(User user)
        {
            using var db = new LibraryContext();
            db.Users.Add(user);
            db.SaveChanges();
        }

        public bool Update(int id, User updated)
        {
            using var db = new LibraryContext();
            var existing = db.Users.FirstOrDefault(x => x.Id == id);
            if (existing == null) return false;

            existing.FirstName = updated.FirstName;
            existing.LastName = updated.LastName;
            existing.Email = updated.Email;

            db.SaveChanges();
            return true;
        }

        public bool Delete(int id)
        {
            using var db = new LibraryContext();
            var existing = db.Users.FirstOrDefault(x => x.Id == id);
            if (existing == null) return false;

            // מחיקת ההשאלות וההזמנות של המשתמש, כדי שלא יישארו רשומות יתומות
            db.Loans.RemoveRange(db.Loans.Where(l => l.UserId == id));
            db.Reservations.RemoveRange(db.Reservations.Where(r => r.UserId == id));
            db.Users.Remove(existing);
            db.SaveChanges();
            return true;
        }
    }
}
