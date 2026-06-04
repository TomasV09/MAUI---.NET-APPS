namespace MauiApp5
{
    public partial class ContactDetailPage : ContentPage
    {
        // Parameterless constructor required by XAML/Shell when creating the page via DataTemplate/route
        public ContactDetailPage()
        {
            InitializeComponent();
            // Try to resolve DatabaseService from the MAUI service provider (may be null in some contexts)
            var db = Shell.Current?.Handler?.MauiContext?.Services.GetService(typeof(DatabaseService)) as DatabaseService;
            BindingContext = new ContactsViewModel(db);
        }

        // Keep existing constructor for explicit construction with a DatabaseService
        public ContactDetailPage(DatabaseService database)
        {
            InitializeComponent();
            BindingContext = new ContactsViewModel(database);
        }
    }
}
