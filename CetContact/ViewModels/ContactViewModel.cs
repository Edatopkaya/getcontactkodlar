using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using CetContact.Data;
using CetContact.Models;

namespace CetContact.ViewModels;

public partial class ContactViewModel : ObservableObject
{
    private readonly CetContactDatabase _database;

    public ContactViewModel(CetContactDatabase database)
    {
        _database = database;
        LoadContacts();
    }

    public ObservableCollection<PhoneContact> Contacts { get; } = [];

    public ObservableCollection<string> PhoneNumbers { get; } = [];

    [ObservableProperty]
    public partial string Name { get; set; } = "";

    [ObservableProperty]
    public partial string NewPhoneInput { get; set; } = "";

    [ObservableProperty]
    public partial string Email { get; set; } = "";

    [ObservableProperty]
    public partial string SearchText { get; set; } = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SaveButtonText))]
    public partial PhoneContact? SelectedContact { get; set; }

    public string SaveButtonText => SelectedContact == null ? "Add" : "Update";

  
    partial void OnSearchTextChanged(string value)
    {
        LoadContacts();
    }

    
    partial void OnSelectedContactChanged(PhoneContact? value)
    {
        try
        {
            Name = value?.Name ?? "";
            Email = value?.Email ?? "";
            NewPhoneInput = "";

            PhoneNumbers.Clear();
            if (value != null)
            {
                foreach (var phone in value.PhoneNumbersList)
                    PhoneNumbers.Add(phone);
            }
        }
        catch (Exception ex)
        {
            ShowAlert("Hata", $"Kişi bilgileri yüklenirken hata oluştu: {ex.Message}");
        }
    }

    private void LoadContacts()
    {
        try
        {
            Contacts.Clear();
            var results = string.IsNullOrWhiteSpace(SearchText)
                ? _database.GetAll()
                : _database.SearchContacts(SearchText);

            foreach (var contact in results)
                Contacts.Add(contact);
        }
        catch (Exception ex)
        {
            ShowAlert("Hata", $"Kişiler listelenirken hata oluştu: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task AddPhoneAsync()
    {
        try
        {
            string cleanedPhone = NewPhoneInput?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(cleanedPhone))
            {
                await ShowAlertAsync("Uyarı", "Lütfen bir telefon numarası giriniz.");
                return;
            }

          
            if (!cleanedPhone.All(char.IsDigit))
            {
                await ShowAlertAsync("Geçersiz Numara", "Telefon numarası sadece rakamlardan oluşmalıdır.");
                return;
            }

            if (PhoneNumbers.Contains(cleanedPhone))
            {
                await ShowAlertAsync("Uyarı", "Bu telefon numarası zaten listede mevcut.");
                return;
            }

            PhoneNumbers.Add(cleanedPhone);
            NewPhoneInput = "";
        }
        catch (Exception ex)
        {
            await ShowAlertAsync("Hata", $"Numara eklenirken hata oluştu: {ex.Message}");
        }
    }

  
    [RelayCommand]
    private async Task RemovePhoneAsync(string phoneToRemove)
    {
        try
        {
            if (!string.IsNullOrEmpty(phoneToRemove) && PhoneNumbers.Contains(phoneToRemove))
            {
                PhoneNumbers.Remove(phoneToRemove);
            }
        }
        catch (Exception ex)
        {
            await ShowAlertAsync("Hata", $"Numara silinirken hata oluştu: {ex.Message}");
        }
    }

   
    [RelayCommand]
    private async Task SaveAsync()
    {
        try
        {
            string trimmedName = Name?.Trim() ?? "";
            string trimmedEmail = Email?.Trim() ?? "";

            // Eğer kullanıcı numarayı kutuya yazıp "+ Ekle" butonuna basmayı unuttuysa otomatik doğrula ve ekle
            if (!string.IsNullOrWhiteSpace(NewPhoneInput))
            {
                string pendingPhone = NewPhoneInput.Trim();
                if (!pendingPhone.All(char.IsDigit))
                {
                    await ShowAlertAsync("Geçersiz Numara", "Telefon numarası sadece rakamlardan oluşmalıdır.");
                    return;
                }
                if (!PhoneNumbers.Contains(pendingPhone))
                {
                    PhoneNumbers.Add(pendingPhone);
                }
                NewPhoneInput = "";
            }

            if (string.IsNullOrWhiteSpace(trimmedName))
            {
                await ShowAlertAsync("Eksik Bilgi", "Lütfen kişi adını giriniz.");
                return;
            }

         
            if (PhoneNumbers.Count == 0)
            {
                await ShowAlertAsync("Eksik Bilgi", "Lütfen en az bir geçerli telefon numarası ekleyiniz.");
                return;
            }

            if (string.IsNullOrWhiteSpace(trimmedEmail) || !IsValidEmail(trimmedEmail))
            {
                await ShowAlertAsync("Geçersiz E-posta", "Lütfen geçerli bir e-posta adresi giriniz (örn: kullanici@domain.com).");
                return;
            }

            var contactToSave = new PhoneContact
            {
                Name = trimmedName,
                Email = trimmedEmail,
                PhoneNumbersList = PhoneNumbers.ToList()
            };

            if (SelectedContact == null)
            {
                _database.AddContact(contactToSave);
            }
            else
            {
                contactToSave.Id = SelectedContact.Id;
                _database.Update(contactToSave);
            }

            LoadContacts();
            Clear();
        }
        catch (Exception ex)
        {
            await ShowAlertAsync("Kayıt Hatası", $"Kişi kaydedilirken beklenmeyen bir hata oluştu: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        try
        {
            if (SelectedContact == null) return;

            _database.Delete(SelectedContact.Id);
            LoadContacts();
            Clear();
        }
        catch (Exception ex)
        {
            await ShowAlertAsync("Silme Hatası", $"Kişi silinirken hata oluştu: {ex.Message}");
        }
    }

    [RelayCommand]
    private void Clear()
    {
        try
        {
            SelectedContact = null;
            Name = "";
            NewPhoneInput = "";
            Email = "";
            PhoneNumbers.Clear();
        }
        catch (Exception ex)
        {
            ShowAlert("Hata", $"Form temizlenirken hata oluştu: {ex.Message}");
        }
    }

    private static bool IsValidEmail(string email)
    {
        return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
    }

    private static Task ShowAlertAsync(string title, string message)
    {
        var mainPage = Application.Current?.Windows.FirstOrDefault()?.Page;
        if (mainPage != null)
            return mainPage.DisplayAlert(title, message, "Tamam");
        return Task.CompletedTask;
    }

    private static void ShowAlert(string title, string message)
    {
        MainThread.BeginInvokeOnMainThread(async () => await ShowAlertAsync(title, message));
    }
}