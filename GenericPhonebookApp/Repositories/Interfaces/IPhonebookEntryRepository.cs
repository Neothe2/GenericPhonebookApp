using GenericPhonebookApp.Models;

namespace GenericPhonebookApp.Repositories.Interfaces;

public interface IPhonebookEntryRepository
{
    Task<IEnumerable<PhonebookEntry>> GetAll();
    Task<PhonebookEntry?> GetById(int id);
    Task Add(PhonebookEntry entry);
    Task Update(PhonebookEntry entry);
    Task Delete(int id);
}
