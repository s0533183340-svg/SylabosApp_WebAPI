using System.Collections.Generic;
using DTO;

namespace BL
{
    public interface IUserBL
    {
        List<UserDTO> GetAll();
        UserDTO? GetById(int id);
        UserDTO AddNew(UserDTO user);
        bool Update(int id, UserDTO user);
        bool Delete(int id);
    }
}
