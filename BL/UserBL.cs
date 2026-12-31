using System.Collections.Generic;
using AutoMapper;
using DAL;
using DTO;
using Entities;

namespace BL
{
    // המרה בין Entity ל-DTO באמצעות AutoMapper שמוזרק ב-DI
    public class UserBL : IUserBL
    {
        private readonly IUserDAL _dal;
        private readonly IMapper _mapper;

        public UserBL(IUserDAL dal, IMapper mapper)
        {
            _dal = dal;
            _mapper = mapper;
        }

        public List<UserDTO> GetAll()
        {
            return _mapper.Map<List<UserDTO>>(_dal.GetAll());
        }

        public UserDTO? GetById(int id)
        {
            return _mapper.Map<UserDTO?>(_dal.GetById(id));
        }

        public UserDTO AddNew(UserDTO user)
        {
            var entity = _mapper.Map<User>(user);
            entity.Id = 0; // המזהה נקבע במסד הנתונים
            _dal.AddNew(entity);
            return _mapper.Map<UserDTO>(entity);
        }

        public bool Update(int id, UserDTO user)
        {
            return _dal.Update(id, _mapper.Map<User>(user));
        }

        public bool Delete(int id)
        {
            return _dal.Delete(id);
        }
    }
}
