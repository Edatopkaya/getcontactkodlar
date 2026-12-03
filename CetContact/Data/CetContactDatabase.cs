using CetContact.Models;
using SQLite;

namespace CetContact.Data;

public class CetContactDatabase
{
    private SQLiteConnection db;

    private void CreateDatabase()
    {
        try
        {
            var path = Path.Combine(FileSystem.AppDataDirectory, "contacts.db3");
            db = new SQLiteConnection(path);
            db.CreateTable<PhoneContact>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Veritabanı oluşturma hatası: {ex.Message}");
            throw;
        }
    }

    public CetContactDatabase()
    {
        CreateDatabase();
    }

    public List<PhoneContact> GetAll()
    {
        try
        {
            return db.Table<PhoneContact>().OrderBy(p => p.Name).ToList();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Listeleme hatası: {ex.Message}");
            return new List<PhoneContact>();
        }
    }

    public List<PhoneContact> SearchContacts(string query)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(query))
                return GetAll();

            string lowerQuery = query.ToLower().Trim();

            return db.Table<PhoneContact>()
                     .ToList()
                     .Where(p =>
                         (!string.IsNullOrEmpty(p.Name) && p.Name.ToLower().Contains(lowerQuery)) ||
                         (!string.IsNullOrEmpty(p.Email) && p.Email.ToLower().Contains(lowerQuery)) ||
                         (!string.IsNullOrEmpty(p.PhoneNumber) && p.PhoneNumber.Contains(lowerQuery)))
                     .OrderBy(p => p.Name)
                     .ToList();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Arama hatası: {ex.Message}");
            return new List<PhoneContact>();
        }
    }

    public void AddContact(PhoneContact contact)
    {
        try
        {
            db.Insert(contact);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ekleme hatası: {ex.Message}");
            throw;
        }
    }

    public void Update(PhoneContact contact)
    {
        try
        {
            db.Update(contact);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Güncelleme hatası: {ex.Message}");
            throw;
        }
    }

    public void Delete(int id)
    {
        try
        {
            db.Delete<PhoneContact>(id);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Silme hatası: {ex.Message}");
            throw;
        }
    }
}