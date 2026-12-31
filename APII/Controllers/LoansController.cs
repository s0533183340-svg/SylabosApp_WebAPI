using BL;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace APII.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoansController : ControllerBase
    {
        private readonly ILoanBL _bl;

        public LoansController(ILoanBL bl)
        {
            _bl = bl;
        }

        [HttpGet]
        public ActionResult<List<LoanDTO>> Get()
        {
            return _bl.GetAll();
        }

        [HttpGet("{id}")]
        public ActionResult<LoanDTO> GetById(int id)
        {
            var loan = _bl.GetById(id);
            if (loan == null) return NotFound();
            return Ok(loan);
        }

        [HttpPost]
        public ActionResult<LoanDTO> CreateNew(LoanDTO loan)
        {
            return Ok(_bl.AddNew(loan));
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id, LoanDTO loan)
        {
            if (!_bl.Update(id, loan)) return NotFound();
            return Ok(loan);
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            if (!_bl.Delete(id)) return NotFound();
            return Ok();
        }
    }
}
