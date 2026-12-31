using System.Collections.Generic;
using AutoMapper;
using DAL;
using DTO;
using Entities;

namespace BL
{
    // המרה בין Entity ל-DTO באמצעות AutoMapper שמוזרק ב-DI
    public class LibraryBookBL : ILibraryBookBL
    {
        private readonly ILibraryBookDAL _dal;
        private readonly IMapper _mapper;

        public LibraryBookBL(ILibraryBookDAL dal, IMapper mapper)
        {
            _dal = dal;
            _mapper = mapper;
        }

        public List<LibraryBookDTO> GetAll()
        {
            return _mapper.Map<List<LibraryBookDTO>>(_dal.GetAll());
        }

        public LibraryBookDTO? GetById(int id)
        {
            var book = _dal.GetById(id);
            return book == null ? null : _mapper.Map<LibraryBookDTO>(book);
        }

        public LibraryBookDTO AddNew(LibraryBookDTO book)
        {
            var entity = _mapper.Map<LibraryBook>(book);
            entity.Id = 0; // המזהה נקבע במסד הנתונים
            _dal.AddNew(entity);

            // אחרי השמירה entity.Id הוא המזהה החדש מ-SQL Server.
            // הספר נשלף שוב כדי להחזיר גם את שם הנושא
            return _mapper.Map<LibraryBookDTO>(_dal.GetById(entity.Id));
        }

        public bool Update(int id, LibraryBookDTO book)
        {
            var entity = _mapper.Map<LibraryBook>(book);
            entity.Id = id; // קובע המזהה שבנתיב, גם אם book.Id הוא 0 או שונה
            return _dal.Update(id, entity);
        }

        public bool Delete(int id)
        {
            return _dal.Delete(id);
        }
    }
}
