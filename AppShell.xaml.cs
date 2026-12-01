namespace FIsioNet
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            // Só telas "empilhadas" são registradas aqui. Login e abas estão no AppShell.xaml:
            // registrar uma aba aqui faria o Shell criar uma página nova a cada navegação.
            Routing.RegisterRoute(nameof(Views.CadastroPage), typeof(Views.CadastroPage));
            Routing.RegisterRoute(nameof(Views.AvisosPage), typeof(Views.AvisosPage));
        }
    }
}
