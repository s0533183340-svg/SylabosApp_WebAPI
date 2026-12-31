using BL;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace APII.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserBL _bl;

        public UsersController(IUserBL bl)
        {
            _bl = bl;
        }

        [HttpGet]
        public ActionResult<List<UserDTO>> Get()
        {
            return _bl.GetAll();
        }

        [HttpGet("{id}")]
        public ActionResult<UserDTO> GetById(int id)
        {
            var user = _bl.GetById(id);
            if (user == null) return NotFound();
            return Ok(user);
        }

        [HttpPost]
        public ActionResult<UserDTO> CreateNew(UserDTO user)
        {
            return Ok(_bl.AddNew(user));
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id, UserDTO user)
        {
            if (!_bl.Update(id, user)) return NotFound();
            return Ok(user);
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            if (!_bl.Delete(id)) return NotFound();
            return Ok();
        }
    }
}
