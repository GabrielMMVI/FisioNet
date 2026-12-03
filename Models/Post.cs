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
    public string LikesCount { get; set; } = "0";
    public string SavesCount { get; set; } = "0";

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