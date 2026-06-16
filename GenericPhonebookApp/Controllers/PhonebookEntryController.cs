using GenericPhonebookApp.Data;
using GenericPhonebookApp.Models;
using GenericPhonebookApp.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GenericPhonebookApp.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PhonebookEntryController : ControllerBase
{
    ApplicationDbContext _context;
    IPhonebookEntryRepository repository;

    public PhonebookEntryController(
        ApplicationDbContext context,
        IPhonebookEntryRepository repository
    )
    {
        this._context = context;
        this.repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var phonebookEntries = await repository.GetAll();
        return Ok(phonebookEntries);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var phonebookEntry = await repository.GetById(id);
        return Ok(phonebookEntry);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] PhonebookEntry phonebookEntry)
    {
        await repository.Add(phonebookEntry);
        return Created();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, [FromBody] PhonebookEntry phonebookEntry)
    {
        await repository.Update(phonebookEntry);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await repository.Delete(id);
        return NoContent();
    }
}
