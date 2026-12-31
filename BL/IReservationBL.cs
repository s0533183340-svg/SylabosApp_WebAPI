using System.Collections.Generic;
using DTO;

namespace BL
{
    public interface IReservationBL
    {
        List<ReservationDTO> GetAll();
        ReservationDTO? GetById(int id);
        ReservationDTO AddNew(ReservationDTO reservation);
        bool Update(int id, ReservationDTO reservation);
        bool Delete(int id);
    }
}
