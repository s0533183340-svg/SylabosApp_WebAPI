using System.Collections.Generic;
using DTO;

namespace BL
{
    public interface ILoanBL
    {
        List<LoanDTO> GetAll();
        LoanDTO? GetById(int id);
        LoanDTO AddNew(LoanDTO loan);
        bool Update(int id, LoanDTO loan);
        bool Delete(int id);
    }
}
