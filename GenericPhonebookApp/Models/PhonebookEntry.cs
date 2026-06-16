namespace GenericPhonebookApp.Models;

// Make this class entity framework suitable
public class PhonebookEntry
{
    public int id { get; set; }
    public string Name { get; set; }
    public string PhoneNumber { get; set; }
    public string Address { get; set; }

    // constructor
    public PhonebookEntry(string name, string phoneNumber, string address)
    {
        this.Name = name;
        this.PhoneNumber = phoneNumber;
        this.Address = address;
    }
}
