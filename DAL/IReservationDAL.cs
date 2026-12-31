using System.Collections.Generic;
using Entities;

namespace DAL
{
    public interface IReservationDAL
    {
        List<Reservation> GetAll();
        Reservation? GetById(int id);
        void AddNew(Reservation reservation);
        bool Update(int id, Reservation updated);
        bool Delete(int id);
    }
}
