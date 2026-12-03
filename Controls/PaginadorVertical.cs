using System.Collections;
using System.Collections.Specialized;

namespace FIsioNet.Controls;

/// <summary>
/// Feed em tela cheia: arrasta na vertical, um item por vez, em loop infinito.
/// Mantém só 3 telas (anterior, atual e próxima) e as reaproveita depois que a animação termina.
/// Substitui o CarouselView, que perdia o gesto ao criar players de vídeo durante a rolagem.
/// </summary>
[ContentProperty(nameof(ItemTemplate))]
public class PaginadorVertical : ContentView
{
    private const double FracaoMinima = 0.2;        // da altura, para trocar de item ao soltar
    private const double VelocidadeMinima = 0.4;    // dp/ms: arrasto rápido troca mesmo se for curto
    private const uint DuracaoMs = 220;
    private const string NomeAnimacao = "pagina";

    public static readonly BindableProperty ItemsSourceProperty = BindableProperty.Create(
        nameof(ItemsSource), typeof(IList), typeof(PaginadorVertical), null,
        propertyChanged: (b, antigo, novo) => ((PaginadorVertical)b).ItensTrocados(antigo, novo));

    public static readonly BindableProperty ItemTemplateProperty = BindableProperty.Create(
        nameof(ItemTemplate), typeof(DataTemplate), typeof(PaginadorVertical), null,
        propertyChanged: (b, _, _) => ((PaginadorVertical)b).CriarTelas());

    private readonly Grid _area = new() { IsClippedToBounds = true };
    private View[] _telas = [];     // [anterior, atual, próxima]
    private int _indice;
    private object? _itemAtual;
    private double _deslocamento;

    // Estado do arrasto
    private bool _arrastando;
    private bool? _vertical;
    private double _ultimoY, _velocidade;
    private long _ultimoInstante;

    /// <summary>Disparado quando um item termina de ocupar a tela.</summary>
    public event EventHandler<object?>? ItemAtualMudou;

    public IList? ItemsSource
    {
        get => (IList?)GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    public DataTemplate? ItemTemplate
    {
        get => (DataTemplate?)GetValue(ItemTemplateProperty);
        set => SetValue(ItemTemplateProperty, value);
    }

    public PaginadorVertical()
    {
        Content = _area;
        _area.SizeChanged += (_, _) => Posicionar(_deslocamento);

        // O gesto fica na área fixa: se ficasse nas telas, elas se moveriam junto com a referência do toque
        var arrasto = new PanGestureRecognizer();
        arrasto.PanUpdated += OnArrasto;
        _area.GestureRecognizers.Add(arrasto);
    }

    private int Total => ItemsSource?.Count ?? 0;

    private void ItensTrocados(object? antigo, object? novo)
    {
        if (antigo is INotifyCollectionChanged a) a.CollectionChanged -= OnColecaoMudou;
        if (novo is INotifyCollectionChanged n) n.CollectionChanged += OnColecaoMudou;
        _indice = 0;
        CarregarItens();
    }

    private void OnColecaoMudou(object? sender, NotifyCollectionChangedEventArgs e)
    {
        // Continua no mesmo item, mesmo que ele tenha mudado de posição
        var posicao = _itemAtual is null ? -1 : ItemsSource!.IndexOf(_itemAtual);
        _indice = posicao >= 0 ? posicao : Math.Clamp(_indice, 0, Math.Max(0, Total - 1));
        CarregarItens();
    }

    private void CriarTelas()
    {
        _area.Children.Clear();
        _telas = [];
        if (ItemTemplate is null) return;

        _telas = new View[3];
        for (var i = 0; i < _telas.Length; i++)
        {
            _telas[i] = (View)ItemTemplate.CreateContent();
            _area.Children.Add(_telas[i]);
        }
        CarregarItens();
    }

    private void CarregarItens()
    {
        if (_telas.Length == 0) return;

        for (var i = 0; i < _telas.Length; i++)
        {
            // Sem outros itens não há para onde rolar
            var visivel = Total > 1 || (i == 1 && Total == 1);
            _telas[i].IsVisible = visivel;

            // Sem item, usa null explícito para a tela não herdar o BindingContext da página
            var item = visivel ? ItemsSource![Circular(_indice + i - 1)] : null;
            if (!ReferenceEquals(_telas[i].BindingContext, item) || item is null)
                _telas[i].BindingContext = item;
        }

        Posicionar(0);

        var atual = Total > 0 ? ItemsSource![_indice] : null;
        if (ReferenceEquals(atual, _itemAtual)) return;
        _itemAtual = atual;
        ItemAtualMudou?.Invoke(this, atual);
    }

    private int Circular(int i) => ((i % Total) + Total) % Total;

    private void Posicionar(double deslocamento)
    {
        _deslocamento = deslocamento;
        for (var i = 0; i < _telas.Length; i++)
            _telas[i].TranslationY = (i - 1) * _area.Height + deslocamento;
    }

    private void OnArrasto(object? sender, PanUpdatedEventArgs e)
    {
        switch (e.StatusType)
        {
            case GestureStatus.Started:
                // Conclui na hora uma troca ainda em andamento
                this.AbortAnimation(NomeAnimacao);
                _arrastando = Total > 1 && _area.Height > 0;
                _vertical = null;
                _ultimoY = _velocidade = 0;
                _ultimoInstante = Environment.TickCount64;
                break;

            case GestureStatus.Running when _arrastando:
                // Arrasto horizontal é troca de aba, não de post
                _vertical ??= Math.Abs(e.TotalY) >= Math.Abs(e.TotalX);
                if (_vertical == false) return;

                var agora = Environment.TickCount64;
                var intervalo = agora - _ultimoInstante;
                if (intervalo > 0)
                {
                    _velocidade = (e.TotalY - _ultimoY) / intervalo;
                    _ultimoInstante = agora;
                    _ultimoY = e.TotalY;
                }
                Posicionar(Math.Clamp(e.TotalY, -_area.Height, _area.Height));
                break;

            case GestureStatus.Completed when _arrastando:
                _arrastando = false;
                Soltar();
                break;

            case GestureStatus.Canceled when _arrastando:
                _arrastando = false;
                Animar(0);
                break;
        }
    }

    private void Soltar()
    {
        // Dedo parado antes de soltar: vale só a distância
        if (Environment.TickCount64 - _ultimoInstante > 100) _velocidade = 0;

        var rapido = Math.Abs(_velocidade) >= VelocidadeMinima;
        var longe = Math.Abs(_deslocamento) >= _area.Height * FracaoMinima;
        var sentido = rapido ? Math.Sign(_velocidade) : Math.Sign(_deslocamento);

        // Um arrasto rápido de volta ao ponto de partida cancela a troca
        var troca = (rapido || longe) && sentido == Math.Sign(_deslocamento);
        Animar(troca ? sentido : 0);
    }

    // sentido: -1 = para cima (próximo), 1 = para baixo (anterior), 0 = volta ao lugar
    private void Animar(int sentido)
    {
        new Animation(Posicionar, _deslocamento, sentido * _area.Height, Easing.CubicOut)
            .Commit(this, NomeAnimacao, 16, DuracaoMs, finished: (_, _) => Concluir(sentido));
    }

    private void Concluir(int sentido)
    {
        if (sentido < 0)
        {
            _telas = [_telas[1], _telas[2], _telas[0]];
            _indice = Circular(_indice + 1);
        }
        else if (sentido > 0)
        {
            _telas = [_telas[2], _telas[0], _telas[1]];
            _indice = Circular(_indice - 1);
        }
        CarregarItens();
    }
}
