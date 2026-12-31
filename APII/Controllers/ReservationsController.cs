using BL;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace APII.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReservationsController : ControllerBase
    {
        private readonly IReservationBL _bl;

        public ReservationsController(IReservationBL bl)
        {
            _bl = bl;
        }

        [HttpGet]
        public ActionResult<List<ReservationDTO>> Get()
        {
            return _bl.GetAll();
        }

        [HttpGet("{id}")]
        public ActionResult<ReservationDTO> GetById(int id)
        {
            var reservation = _bl.GetById(id);
            if (reservation == null) return NotFound();
            return Ok(reservation);
        }

        [HttpPost]
        public ActionResult<ReservationDTO> CreateNew(ReservationDTO reservation)
        {
            return Ok(_bl.AddNew(reservation));
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id, ReservationDTO reservation)
        {
            if (!_bl.Update(id, reservation)) return NotFound();
            return Ok(reservation);
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            if (!_bl.Delete(id)) return NotFound();
            return Ok();
        }
    }
}
