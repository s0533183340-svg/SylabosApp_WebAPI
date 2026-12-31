using System.Collections.Generic;
using System.Linq;
using Entities;

namespace DAL
{
    public class LoanDAL : ILoanDAL
    {
        public List<Loan> GetAll()
        {
            using var db = new LibraryContext();
            return db.Loans.ToList();
        }

        public Loan? GetById(int id)
        {
            using var db = new LibraryContext();
            return db.Loans.FirstOrDefault(x => x.Id == id);
        }

        public void AddNew(Loan loan)
        {
            using var db = new LibraryContext();
            db.Loans.Add(loan);
            db.SaveChanges();
        }

        public bool Update(int id, Loan updated)
        {
            using var db = new LibraryContext();
            var existing = db.Loans.FirstOrDefault(x => x.Id == id);
            if (existing == null) return false;

            existing.LoanDate = updated.LoanDate;
            existing.ReturnDate = updated.ReturnDate;
            existing.IsReturned = updated.IsReturned;
            existing.UserId = updated.UserId;
            existing.LibraryBookId = updated.LibraryBookId;

            db.SaveChanges();
            return true;
        }

        public bool Delete(int id)
        {
            using var db = new LibraryContext();
            var existing = db.Loans.FirstOrDefault(x => x.Id == id);
            if (existing == null) return false;

            db.Loans.Remove(existing);
            db.SaveChanges();
            return true;
        }
    }
}
