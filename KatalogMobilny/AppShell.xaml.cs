namespace KatalogMobilny
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(DodajProduktPage), typeof(DodajProduktPage));
        }
    }
}
