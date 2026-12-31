using System.Collections.Generic;
using System.Linq;
using Entities;

namespace DAL
{
    public class ReservationDAL : IReservationDAL
    {
        public List<Reservation> GetAll()
        {
            using var db = new LibraryContext();
            return db.Reservations.ToList();
        }

        public Reservation? GetById(int id)
        {
            using var db = new LibraryContext();
            return db.Reservations.FirstOrDefault(x => x.Id == id);
        }

        public void AddNew(Reservation reservation)
        {
            using var db = new LibraryContext();
            db.Reservations.Add(reservation);
            db.SaveChanges();
        }

        public bool Update(int id, Reservation updated)
        {
            using var db = new LibraryContext();
            var existing = db.Reservations.FirstOrDefault(x => x.Id == id);
            if (existing == null) return false;

            existing.ReservationDate = updated.ReservationDate;
            existing.Status = updated.Status;
            existing.UserId = updated.UserId;
            existing.LibraryBookId = updated.LibraryBookId;

            db.SaveChanges();
            return true;
        }

        public bool Delete(int id)
        {
            using var db = new LibraryContext();
            var existing = db.Reservations.FirstOrDefault(x => x.Id == id);
            if (existing == null) return false;

            db.Reservations.Remove(existing);
            db.SaveChanges();
            return true;
        }
    }
}
