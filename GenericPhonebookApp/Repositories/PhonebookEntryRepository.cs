using GenericPhonebookApp.Data;
using GenericPhonebookApp.Models;
using GenericPhonebookApp.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

public class PhonebookEntryRepository : IPhonebookEntryRepository
{
    private readonly ApplicationDbContext _context;

    public PhonebookEntryRepository(ApplicationDbContext context)
    {
        this._context = context;
    }

    public async Task<IEnumerable<PhonebookEntry>> GetAll()
    {
        return await _context.PhonebookEntries.ToListAsync();
    }

    public async Task<PhonebookEntry?> GetById(int id)
    {
        return await _context.PhonebookEntries.FindAsync(id);
    }

    public async Task Add(PhonebookEntry entry)
    {
        await _context.PhonebookEntries.AddAsync(entry);
        await _context.SaveChangesAsync();
    }

    public async Task Update(PhonebookEntry entry)
    {
        _context.PhonebookEntries.Update(entry);
        await _context.SaveChangesAsync();
    }

    public async Task Delete(int id)
    {
        var entry = _context.PhonebookEntries.Where(entry => entry.id == id);
        if (await entry.FirstOrDefaultAsync() != null)
        {
            _context.PhonebookEntries.Remove(await entry.FirstOrDefaultAsync()!);
        }
        await _context.SaveChangesAsync();
    }
}
