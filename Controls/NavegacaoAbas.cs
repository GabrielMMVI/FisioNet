using FIsioNet.Views;

namespace FIsioNet.Controls;

/// <summary>Ponto único para trocar de aba (toque no rodapé ou deslize horizontal).</summary>
public static class NavegacaoAbas
{
    // Ordem das abas, da esquerda para a direita (a mesma do BottomNavBar)
    private static readonly string[] Ordem =
    {
        nameof(FeedPage), nameof(CursosPage), nameof(PostPage), nameof(SimuladosPage), nameof(ProfilePage)
    };

    private static bool _navegando;

    /// <summary>Aba para onde o deslize leva, ou null se não houver (ex.: login, ou a última aba).</summary>
    public static string? RotaVizinha(bool paraEsquerda)
    {
        var pagina = Shell.Current?.CurrentPage;
        if (pagina is null) return null;

        // Avisos não é uma aba: deslizar para a direita volta ao Feed
        if (pagina is AvisosPage) return paraEsquerda ? null : nameof(FeedPage);

        var atual = Array.IndexOf(Ordem, pagina.GetType().Name);
        if (atual < 0) return null;

        var destino = atual + (paraEsquerda ? 1 : -1);
        return destino >= 0 && destino < Ordem.Length ? Ordem[destino] : null;
    }

    public static async Task IrParaAsync(string rota)
    {
        if (_navegando || Shell.Current is null) return;

        _navegando = true;
        try
        {
            // Rota absoluta: o Shell só troca a aba visível, reaproveitando a página já criada.
            await Shell.Current.GoToAsync($"//{rota}", false);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[NavegacaoAbas] Erro ao navegar para {rota}: {ex}");
            if (Shell.Current?.CurrentPage is Page pagina)
                await pagina.DisplayAlertAsync("Erro de navegação", ex.Message, "OK");
        }
        finally
        {
            _navegando = false;
        }
    }
}
