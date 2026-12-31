using System.Collections.Generic;
using Entities;

namespace DAL
{
    public interface ILoanDAL
    {
        List<Loan> GetAll();
        Loan? GetById(int id);
        void AddNew(Loan loan);
        bool Update(int id, Loan updated);
        bool Delete(int id);
    }
}
