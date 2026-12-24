using System.Collections.Generic;
using DAL;
using Entities;

namespace BL
{
    public class LibrarySubjectBL : ILibrarySubjectBL
    {
        private readonly ILibrarySubjectDAL _dal;

        public LibrarySubjectBL(ILibrarySubjectDAL dal)
        {
            _dal = dal;
        }

        public List<LibrarySubject> GetAll()
        {
            return _dal.GetAll();
        }

        public LibrarySubject GetById(int id)
        {
            return _dal.GetById(id);
        }

        public void AddNew(LibrarySubject subject)
        {
            _dal.AddNew(subject);
        }

        public void Update(LibrarySubject subject)
        {
            _dal.Update(subject);
        }

        public void Delete(int id)
        {
            _dal.Delete(id);
        }
    }
}