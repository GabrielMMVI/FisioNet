using System.ComponentModel;

namespace FIsioNet.Models;

public class Post : INotifyPropertyChanged
{
    // Autor
    public string AuthorName { get; set; } = string.Empty;
    public string AuthorSpecialty { get; set; } = string.Empty;
    public string AuthorRegistration { get; set; } = string.Empty;
    public bool AuthorIsVerified { get; set; }
    public string AuthorAvatar { get; set; } = string.Empty;

    // Conteúdo do post
    public string MediaSource { get; set; } = string.Empty;
    public string VideoSource { get; set; } = string.Empty;   // vídeo empacotado no app (vazio = post de imagem)
    public string Description { get; set; } = string.Empty;

    // Tags (CID, método, etc.)
    public string TagCid { get; set; } = string.Empty;
    public string TagMethod { get; set; } = string.Empty;

    // Interações
    public string SavesCount { get; set; } = "0";

    // Curtidas: o total mostrado é a contagem original mais a curtida do usuário, se houver.
    // Descurtir apenas desfaz a curtida do usuário; a contagem original nunca é alterada.
    public int CurtidasOriginais { get; set; }

    private bool _curtido;
    public bool Curtido
    {
        get => _curtido;
        set
        {
            if (_curtido == value) return;
            _curtido = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Curtido)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(LikesCount)));
        }
    }

    public string LikesCount => (CurtidasOriginais + (Curtido ? 1 : 0)).ToString("N0", PtBr);

    private static readonly System.Globalization.CultureInfo PtBr = new("pt-BR");

    // Post visível no feed no momento: só ele reproduz o vídeo
    private bool _ativo;
    public bool Ativo
    {
        get => _ativo;
        set
        {
            if (_ativo == value) return;
            _ativo = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Ativo)));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}