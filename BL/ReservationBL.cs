using System.Collections.Generic;
using AutoMapper;
using DAL;
using DTO;
using Entities;

namespace BL
{
    // המרה בין Entity ל-DTO באמצעות AutoMapper שמוזרק ב-DI
    public class ReservationBL : IReservationBL
    {
        private readonly IReservationDAL _dal;
        private readonly IMapper _mapper;

        public ReservationBL(IReservationDAL dal, IMapper mapper)
        {
            _dal = dal;
            _mapper = mapper;
        }

        public List<ReservationDTO> GetAll()
        {
            return _mapper.Map<List<ReservationDTO>>(_dal.GetAll());
        }

        public ReservationDTO? GetById(int id)
        {
            return _mapper.Map<ReservationDTO?>(_dal.GetById(id));
        }

        public ReservationDTO AddNew(ReservationDTO reservation)
        {
            var entity = _mapper.Map<Reservation>(reservation);
            entity.Id = 0; // המזהה נקבע במסד הנתונים
            _dal.AddNew(entity);
            return _mapper.Map<ReservationDTO>(entity);
        }

        public bool Update(int id, ReservationDTO reservation)
        {
            return _dal.Update(id, _mapper.Map<Reservation>(reservation));
        }

        public bool Delete(int id)
        {
            return _dal.Delete(id);
        }
    }
}
