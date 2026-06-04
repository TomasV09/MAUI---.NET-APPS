using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Threading.Tasks;

namespace MauiApp5
{
    public partial class ContactsViewModel : ObservableObject
    {
        private readonly DatabaseService? _database;

        [ObservableProperty]
        private ObservableCollection<Contact> contacts;

        [ObservableProperty]
        private Contact currentContact;

        [ObservableProperty]
        private string searchText;

        // Constructor vacío para que XAML pueda instanciarlo
        public ContactsViewModel()
        {
            contacts = new ObservableCollection<Contact>();
        }

        // Constructor con dependencia (cuando se inyecta DatabaseService)
        public ContactsViewModel(DatabaseService database)
        {
            _database = database;
            LoadContactsCommand.Execute(null);
        }

        [RelayCommand]
        private async Task LoadContacts()
        {
            if (_database == null) return;
            var contactList = await _database.GetContactsAsync();
            Contacts = new ObservableCollection<Contact>(contactList);
        }

        [RelayCommand]
        private async Task SaveContact()
        {
            if (_database == null || CurrentContact == null) return;
            await _database.SaveContactAsync(CurrentContact);
            await LoadContacts();
            await Shell.Current.GoToAsync("..");
        }

        [RelayCommand]
        private async Task DeleteContact(Contact contact)
        {
            if (_database == null || contact == null) return;

            bool confirm = await Shell.Current.DisplayAlert("Confirmar",
                $"¿Eliminar a {contact.Name}?", "Sí", "No");

            if (confirm)
            {
                await _database.DeleteContactAsync(contact);
                await LoadContacts();
            }
        }

        [RelayCommand]
        private async Task Search()
        {
            if (_database == null) return;

            if (string.IsNullOrWhiteSpace(SearchText))
            {
                await LoadContacts();
            }
            else
            {
                var results = await _database.SearchContactsAsync(SearchText);
                Contacts = new ObservableCollection<Contact>(results);
            }
        }

        [RelayCommand]
        private async Task NewContact()
        {
            CurrentContact = new Contact();
            await Shell.Current.GoToAsync($"///{nameof(ContactDetailPage)}");
        }
    }
}
