using BL;
using Entities;
using Microsoft.AspNetCore.Mvc;

namespace APII.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LibrarySubjectsController : ControllerBase
{
    private readonly ILibrarySubjectBL _bl;

    public LibrarySubjectsController(ILibrarySubjectBL bl)
    {
        _bl = bl;
    }

    [HttpGet]
    public ActionResult<List<LibrarySubject>> Get()
    {
        return _bl.GetAll();
    }

    [HttpGet("{id}")]
    public ActionResult<LibrarySubject> GetById(int id)
    {
        var subject = _bl.GetById(id);

        if (subject == null)
            return NotFound();

        return subject;
    }

    [HttpPost]
    public ActionResult<LibrarySubject> CreateNew(LibrarySubject subject)
    {
        _bl.AddNew(subject);

        return CreatedAtAction(
            nameof(GetById),
            new { id = subject.Id },
            subject
        );
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, LibrarySubject subject)
    {
        if (id != subject.Id)
            return BadRequest();

        var existing = _bl.GetById(id);

        if (existing == null)
            return NotFound();

        _bl.Update(subject);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var existing = _bl.GetById(id);

        if (existing == null)
            return NotFound();

        _bl.Delete(id);

        return NoContent();
    }
}