using System.Collections.Generic;
using System.Linq;
using DAL;
using DTO;
using Entities;

namespace BL
{
    // המרה בין Entity ל-DTO באמצעות פונקציות convert שנכתבו ידנית
    public class LibrarySubjectBL : ILibrarySubjectBL
    {
        private readonly ILibrarySubjectDAL _dal;

        public LibrarySubjectBL(ILibrarySubjectDAL dal)
        {
            _dal = dal;
        }

        public List<LibrarySubjectDTO> GetAll()
        {
            return _dal.GetAll().Select(ConvertToDTO).ToList();
        }

        public LibrarySubjectDTO? GetById(int id)
        {
            var subject = _dal.GetById(id);
            return subject == null ? null : ConvertToDTO(subject);
        }

        public LibrarySubjectDTO AddNew(LibrarySubjectDTO subject)
        {
            var entity = ConvertToEntity(subject);
            entity.Id = 0; // המזהה נקבע במסד הנתונים
            _dal.AddNew(entity);
            return ConvertToDTO(entity);
        }

        public void Update(LibrarySubjectDTO subject)
        {
            _dal.Update(ConvertToEntity(subject));
        }

        public void Delete(int id)
        {
            _dal.Delete(id);
        }

        private static LibrarySubjectDTO ConvertToDTO(LibrarySubject subject)
        {
            return new LibrarySubjectDTO
            {
                Id = subject.Id,
                SubjectName = subject.SubjectName
            };
        }

        private static LibrarySubject ConvertToEntity(LibrarySubjectDTO subject)
        {
            return new LibrarySubject
            {
                Id = subject.Id,
                SubjectName = subject.SubjectName
            };
        }
    }
}
