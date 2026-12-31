
using System.Collections.Generic;
using System.Linq;
using Entities;

namespace DAL
{
    public class LibrarySubjectDAL:ILibrarySubjectDAL
    {
        public List<LibrarySubject> GetAll()
        {
            using var ctx = new LibraryContext();
            return ctx.LibrarySubjects.ToList();
        }

        public LibrarySubject? GetById(int id)
        {
            using var ctx = new LibraryContext();
            return ctx.LibrarySubjects.Find(id);
        }

        public void AddNew(LibrarySubject subject)
        {
            using var ctx = new LibraryContext();
            ctx.LibrarySubjects.Add(subject);
            ctx.SaveChanges();
        }

        public void Update(LibrarySubject subject)
        {
            using var ctx = new LibraryContext();

            var existing = ctx.LibrarySubjects.Find(subject.Id);

            if (existing != null)
            {
                existing.SubjectName = subject.SubjectName;
                ctx.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            using var ctx = new LibraryContext();

            var existing = ctx.LibrarySubjects.Find(id);

            if (existing != null)
            {
                ctx.LibrarySubjects.Remove(existing);
                ctx.SaveChanges();
            }
        }
    }
}
