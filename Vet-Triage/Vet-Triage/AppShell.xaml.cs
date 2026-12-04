namespace Vet_Triage
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Ana sayfa dışındaki tüm sayfalar rota olarak kayıtlı.
            Routing.RegisterRoute(nameof(TriagePage), typeof(TriagePage));
            Routing.RegisterRoute(nameof(ResultPage), typeof(ResultPage));
            Routing.RegisterRoute(nameof(PetsPage), typeof(PetsPage));
            Routing.RegisterRoute(nameof(HistoryPage), typeof(HistoryPage));
            Routing.RegisterRoute(nameof(ClinicsPage), typeof(ClinicsPage));
        }
    }
}
