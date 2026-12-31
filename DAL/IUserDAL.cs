using System.Collections.Generic;
using Entities;

namespace DAL
{
    public interface IUserDAL
    {
        List<User> GetAll();
        User? GetById(int id);
        void AddNew(User user);
        bool Update(int id, User updated);
        bool Delete(int id);
    }
}
