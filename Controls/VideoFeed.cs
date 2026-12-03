using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui.Views;

namespace FIsioNet.Controls;

/// <summary>
/// Vídeo de um post do feed: com som, sem controles e em loop, toca apenas enquanto o post está ativo.
/// O player só é criado quando o post tem vídeo.
/// </summary>
public class VideoFeed : ContentView
{
    // Cor das bordas dos vídeos: preenche a sobra quando a tela não é 9:16
    private static readonly Color CorFundo = Color.FromArgb("#15493C");

    /// <summary>Nome do arquivo de vídeo empacotado no app (vazio = sem vídeo).</summary>
    public static readonly BindableProperty ArquivoProperty = BindableProperty.Create(
        nameof(Arquivo), typeof(string), typeof(VideoFeed), string.Empty,
        propertyChanged: (b, _, _) => ((VideoFeed)b).AtualizarArquivo());

    public static readonly BindableProperty AtivoProperty = BindableProperty.Create(
        nameof(Ativo), typeof(bool), typeof(VideoFeed), false,
        propertyChanged: (b, _, _) => ((VideoFeed)b).AtualizarReproducao());

    private MediaElement? _player;

    public string Arquivo
    {
        get => (string)GetValue(ArquivoProperty);
        set => SetValue(ArquivoProperty, value);
    }

    public bool Ativo
    {
        get => (bool)GetValue(AtivoProperty);
        set => SetValue(AtivoProperty, value);
    }

    public VideoFeed()
    {
        // O toque passa direto para o feed
        InputTransparent = true;
        IsVisible = false;
    }

    private void AtualizarArquivo()
    {
        // O feed reaproveita as telas: sem vídeo, o player não pode cobrir a imagem do post
        IsVisible = !string.IsNullOrEmpty(Arquivo);
        if (!IsVisible)
        {
            _player?.Pause();
            return;
        }

        _player ??= CriarPlayer();
        _player.Source = MediaSource.FromResource(Arquivo);
        AtualizarReproducao();
    }

    private MediaElement CriarPlayer()
    {
        var player = new MediaElement
        {
            // TextureView acompanha a rolagem; o SurfaceView padrão pisca ao se mover
            AndroidViewType = AndroidViewType.TextureView,
            Aspect = Aspect.AspectFit,
            BackgroundColor = CorFundo,
            ShouldAutoPlay = false,
            ShouldLoopPlayback = true,
            ShouldMute = false,
            ShouldShowPlaybackControls = false,
            InputTransparent = true
        };
        player.MediaOpened += (_, _) => Dispatcher.Dispatch(AtualizarReproducao);
        player.MediaFailed += (_, e) =>
            System.Diagnostics.Debug.WriteLine($"[VideoFeed] {Arquivo}: {e.ErrorMessage}");
#if ANDROID
        player.HandlerChanged += (_, _) =>
        {
            if (player.Handler?.PlatformView is Android.Views.View view) PintarFundo(view);
        };
#endif
        Content = player;
        return player;
    }

#if ANDROID
    // O PlayerView nativo é preto por padrão, e a cor do MediaElement não chega até ele
    private static void PintarFundo(Android.Views.View view)
    {
        var cor = Microsoft.Maui.Platform.ColorExtensions.ToPlatform(CorFundo);
        view.SetBackgroundColor(cor);

        if (view is AndroidX.Media3.UI.PlayerView playerView)
            playerView.SetShutterBackgroundColor(cor);
        else if (view is Android.Views.ViewGroup grupo)
            for (var i = 0; i < grupo.ChildCount; i++)
                if (grupo.GetChildAt(i) is { } filha) PintarFundo(filha);
    }
#endif

    private void AtualizarReproducao()
    {
        if (_player is null || !IsVisible) return;

        if (Ativo)
            _player.Play();
        else
            _player.Pause();
    }
}
