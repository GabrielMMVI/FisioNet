using FIsioNet.Views;

namespace FIsioNet.Controls;

public partial class BottomNavBar : ContentView
{
    // Aba -> rota definida no TabBar do AppShell.xaml
    private static readonly Dictionary<string, string> Rotas = new()
    {
        ["Feed"] = nameof(FeedPage),
        ["Cursos"] = nameof(CursosPage),
        ["Publicar"] = nameof(PostPage),
        ["Simulados"] = nameof(SimuladosPage),
        ["Perfil"] = nameof(ProfilePage),
    };

    public static readonly BindableProperty AbaAtualProperty = BindableProperty.Create(
        nameof(AbaAtual), typeof(string), typeof(BottomNavBar), string.Empty,
        propertyChanged: (b, _, _) => ((BottomNavBar)b).AtualizarVisual());

    /// <summary>Aba destacada: Feed, Cursos, Publicar, Simulados ou Perfil.</summary>
    public string AbaAtual
    {
        get => (string)GetValue(AbaAtualProperty);
        set => SetValue(AbaAtualProperty, value);
    }

    public BottomNavBar()
    {
        InitializeComponent();
        AtualizarVisual();
    }

    private void AtualizarVisual()
    {
        var ativa = (Color)Application.Current!.Resources["Primary"];
        var inativa = (Color)Application.Current!.Resources["Gray400"];

        void Estilo(Label label, View? icone, string aba)
        {
            var on = AbaAtual == aba;
            label.TextColor = on ? ativa : inativa;
            label.FontAttributes = on ? FontAttributes.Bold : FontAttributes.None;
            if (icone is not null) icone.Opacity = on ? 1 : 0.5;
        }

        Estilo(LabelFeed, IconFeed, "Feed");
        Estilo(LabelCursos, IconCursos, "Cursos");
        Estilo(LabelPublicar, null, "Publicar");
        Estilo(LabelSimulados, IconSimulados, "Simulados");
        Estilo(LabelPerfil, IconPerfil, "Perfil");
    }

    private async void Tab_Tapped(object? sender, TappedEventArgs e)
    {
        if (e.Parameter is not string aba || aba == AbaAtual) return;
        if (!Rotas.TryGetValue(aba, out var rota)) return;

        await NavegacaoAbas.IrParaAsync(rota);
    }
}
