using BL;
using Entities;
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
        public ActionResult<List<LibraryBook>> Get()
        {
            return _bl.GetAll();
        }

        [HttpGet("{id}")]
        public ActionResult<LibraryBook> GetById(int id)
        {
            var book = _bl.GetById(id);
            if (book == null) return NotFound();
            return Ok(book);
        }

        [HttpPost]
        public ActionResult CreateNew(LibraryBook book)
        {
            _bl.AddNew(book);
            return Ok(book);
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id, LibraryBook book)
        {
            if (!_bl.Update(id, book)) return NotFound();
            return Ok(book);
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            if (!_bl.Delete(id)) return NotFound();
            return Ok();
        }
    }
}