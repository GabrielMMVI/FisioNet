using FIsioNet.Models;
using System.Collections.ObjectModel;

namespace FIsioNet.Views;

public partial class FeedPage : ContentPage
{
    public ObservableCollection<Post> Posts { get; set; } = new();

    public FeedPage()
    {
        InitializeComponent();

        AdicionarVideo("contagem.mp4", "Vídeo de teste: contagem de 1 até 10.", "Teste", "Contagem");
        AdicionarVideo("agachamento.mp4", "Agachamento: 10 repetições.", "10 repetições", "Agachamento");
        AdicionarVideo("alongamento-dorsal.mp4", "Alongamento dorsal: 10 repetições de cada lado.", "10 por lado", "Alongamento");
        AdicionarVideo("mortal-para-tras.mp4", "Mortal para trás.", "1 repetição", "Acrobacia");

        AdicionarVideo("Pre_Pilates.mp4", "Pré-Pilates: exercícios de preparação.", "Pré-Pilates", "Pilates");
        AdicionarVideo("RollUp.mp4", "Roll Up: mobilidade e controle da coluna.", "Roll Up", "Pilates");
        AdicionarVideo("Rotacao_Eixo.mp4", "Rotação no eixo.", "Rotação", "Pilates");

        BindingContext = this;
    }

    private void AdicionarVideo(string arquivo, string descricao, string tag, string metodo) => Posts.Add(new Post
    {
        AuthorName = "FlexPhysio",
        AuthorSpecialty = "Vídeo de exemplo",
        VideoSource = arquivo,
        Description = descricao,
        TagCid = tag,
        TagMethod = metodo
    });

    // ---------- Curtir: o primeiro toque soma 1, o segundo desfaz essa curtida ----------
    private async void OnCurtirTocado(object? sender, TappedEventArgs e)
    {
        if (sender is not Layout botao || botao.BindingContext is not Post post) return;

        post.Curtido = !post.Curtido;

        // Pequeno "pulo" do coração ao curtir
        if (post.Curtido && botao.Children.FirstOrDefault() is VisualElement coracao)
        {
            await coracao.ScaleToAsync(1.3, 90, Easing.CubicOut);
            await coracao.ScaleToAsync(1.0, 110, Easing.CubicIn);
        }
    }

    // ---------- Reprodução: só o post visível toca, e apenas com o feed na tela ----------
    private Post? _postAtual;
    private bool _feedVisivel;
    private Window? _janela;

    private void OnPostAtualMudou(object? sender, object? item)
    {
        _postAtual = item as Post;
        AtualizarReproducao();
    }

    private void AtualizarReproducao()
    {
        var atual = _postAtual ?? Posts.FirstOrDefault();
        foreach (var post in Posts)
            post.Ativo = _feedVisivel && post == atual;
    }

    private void DefinirVisivel(bool visivel)
    {
        _feedVisivel = visivel;
        AtualizarReproducao();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        // Pausa também quando o app vai para segundo plano
        if (_janela is null && Window is not null)
        {
            _janela = Window;
            _janela.Stopped += OnAppParou;
            _janela.Resumed += OnAppVoltou;
        }
        DefinirVisivel(true);
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        if (_janela is not null)
        {
            _janela.Stopped -= OnAppParou;
            _janela.Resumed -= OnAppVoltou;
            _janela = null;
        }
        DefinirVisivel(false);
    }

    private void OnAppParou(object? sender, EventArgs e) => DefinirVisivel(false);
    private void OnAppVoltou(object? sender, EventArgs e) => DefinirVisivel(true);

    private async void BtnProfilePage_Clicked(object? sender, SwipedEventArgs e)
    {
        await Shell.Current.GoToAsync($"//{nameof(ProfilePage)}", false);
    }

    private async void BtnPostPage_Clicked(object? sender, SwipedEventArgs e)
    {
        await Shell.Current.GoToAsync($"//{nameof(PostPage)}", false);
    }
    private async void OnSwipeToCursos(object? sender, SwipedEventArgs e)
    {
        await Shell.Current.GoToAsync($"//{nameof(CursosPage)}", false);
    }
}