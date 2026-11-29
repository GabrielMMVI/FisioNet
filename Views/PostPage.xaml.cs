namespace FIsioNet.Views;

public partial class PostPage : ContentPage
{
    public PostPage()
    {
        InitializeComponent();
    }

    public async void BtnVoltar_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"//{nameof(FeedPage)}", false);
    }

    private async void BtnSubstituir_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert("FisioNet", "Em breve.", "OK");
    }

    private async void BtnReproduzir_Tapped(object sender, EventArgs e)
    {
        await DisplayAlert("FisioNet", "Em breve.", "OK");
    }

    private void Campo_TextChanged(object sender, TextChangedEventArgs e)
    {
        AtualizarEstadoPublicar();
    }

    private void CheckboxEtica_CheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        AtualizarEstadoPublicar();
    }

    private void AtualizarEstadoPublicar()
    {
        var camposPreenchidos =
            !string.IsNullOrWhiteSpace(editorHistoria.Text) &&
            !string.IsNullOrWhiteSpace(editorIntervencao.Text) &&
            !string.IsNullOrWhiteSpace(editorResultados.Text);

        btnPublicar.IsEnabled = camposPreenchidos && checkboxEtica.IsChecked;
    }

    private async void BtnPublicar_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert("FisioNet", "Caso clínico publicado com sucesso!", "OK");
        LimparFormulario();
        await Shell.Current.GoToAsync($"//{nameof(FeedPage)}", false);
    }

    // A página é reaproveitada entre as trocas de aba, então o formulário precisa ser limpo após publicar.
    private void LimparFormulario()
    {
        editorHistoria.Text = string.Empty;
        editorIntervencao.Text = string.Empty;
        editorResultados.Text = string.Empty;
        switchAnonimizacao.IsToggled = false;
        checkboxEtica.IsChecked = false;
    }

    public void BtnPostPage_Clicked(object sender, EventArgs e)
    {
        // Já estamos na aba Publicar, nada a fazer.
    }

    public async void BtnProfilePage_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"//{nameof(ProfilePage)}", false);
    }

    public async void BtnFeedPage_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"//{nameof(FeedPage)}", false);
    }

    public async void BtnEmBreve_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert("FisioNet", "Em breve.", "OK");
    }

    public async void BtnAvisosPage_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(AvisosPage));
    }

    private async void OnSwipeToCursos(object sender, SwipedEventArgs e)
    {
        await Shell.Current.GoToAsync($"//{nameof(CursosPage)}", false);
    }

    private async void OnSwipeToSimulados(object sender, SwipedEventArgs e)
    {
        await Shell.Current.GoToAsync($"//{nameof(SimuladosPage)}", false);
    }

}
