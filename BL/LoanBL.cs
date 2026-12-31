using System.Collections.Generic;
using AutoMapper;
using DAL;
using DTO;
using Entities;

namespace BL
{
    // המרה בין Entity ל-DTO באמצעות AutoMapper שמוזרק ב-DI
    public class LoanBL : ILoanBL
    {
        private readonly ILoanDAL _dal;
        private readonly IMapper _mapper;

        public LoanBL(ILoanDAL dal, IMapper mapper)
        {
            _dal = dal;
            _mapper = mapper;
        }

        public List<LoanDTO> GetAll()
        {
            return _mapper.Map<List<LoanDTO>>(_dal.GetAll());
        }

        public LoanDTO? GetById(int id)
        {
            return _mapper.Map<LoanDTO?>(_dal.GetById(id));
        }

        public LoanDTO AddNew(LoanDTO loan)
        {
            var entity = _mapper.Map<Loan>(loan);
            entity.Id = 0; // המזהה נקבע במסד הנתונים
            _dal.AddNew(entity);
            return _mapper.Map<LoanDTO>(entity);
        }

        public bool Update(int id, LoanDTO loan)
        {
            return _dal.Update(id, _mapper.Map<Loan>(loan));
        }

        public bool Delete(int id)
        {
            return _dal.Delete(id);
        }
    }
}
