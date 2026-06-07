using ContactsApp.Data;
using ContactsApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ContactsApp.Controllers;

public class ContactsController(AppDbContext db) : Controller
{
    public IActionResult Index() => View();

    [HttpGet("/api/contacts")]
    public async Task<IActionResult> GetAll()
    {
        var contacts = await db.Contacts
            .OrderBy(c => c.Name)
            .Select(c => new
            {
                c.Id,
                c.Name,
                c.MobilePhone,
                c.JobTitle,
                BirthDate = c.BirthDate.HasValue ? c.BirthDate.Value.ToString("yyyy-MM-dd") : null
            })
            .ToListAsync();
        return Ok(contacts);
    }

    [HttpPost("/api/contacts")]
    public async Task<IActionResult> Create([FromBody] Contact contact)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        db.Contacts.Add(contact);
        await db.SaveChangesAsync();

        return Ok(new
        {
            contact.Id,
            contact.Name,
            contact.MobilePhone,
            contact.JobTitle,
            BirthDate = contact.BirthDate.HasValue ? contact.BirthDate.Value.ToString("yyyy-MM-dd") : null
        });
    }

    [HttpPut("/api/contacts/{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Contact contact)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var existing = await db.Contacts.FindAsync(id);
        if (existing is null)
            return NotFound();

        existing.Name = contact.Name;
        existing.MobilePhone = contact.MobilePhone;
        existing.JobTitle = contact.JobTitle;
        existing.BirthDate = contact.BirthDate;

        await db.SaveChangesAsync();
        return Ok(new
        {
            existing.Id,
            existing.Name,
            existing.MobilePhone,
            existing.JobTitle,
            BirthDate = existing.BirthDate.HasValue ? existing.BirthDate.Value.ToString("yyyy-MM-dd") : null
        });
    }

    [HttpDelete("/api/contacts/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var contact = await db.Contacts.FindAsync(id);
        if (contact is null)
            return NotFound();

        db.Contacts.Remove(contact);
        await db.SaveChangesAsync();
        return Ok();
    }
}
