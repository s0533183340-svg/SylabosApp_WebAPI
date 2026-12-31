using BL;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace APII.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LibraryBooksController : ControllerBase
    {
        private readonly ILibraryBookBL _bl;

        public LibraryBooksController(ILibraryBookBL bl)
        {
            _bl = bl;
        }

        [HttpGet]
        public ActionResult<List<LibraryBookDTO>> Get()
        {
            return _bl.GetAll();
        }

        [HttpGet("{id}")]
        public ActionResult<LibraryBookDTO> GetById(int id)
        {
            var book = _bl.GetById(id);
            if (book == null) return NotFound();
            return Ok(book);
        }

        [HttpPost]
        public ActionResult<LibraryBookDTO> CreateNew(LibraryBookDTO book)
        {
            var created = _bl.AddNew(book);
            return Ok(created); // כולל ה-Id החדש שנוצר ב-SQL Server
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id, LibraryBookDTO book)
        {
            if (!_bl.Update(id, book)) return NotFound();
            return Ok(_bl.GetById(id));
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            if (!_bl.Delete(id)) return NotFound();
            return Ok();
        }
    }
}
