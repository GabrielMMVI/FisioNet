namespace FIsioNet.Views;

public partial class AvisosPage : ContentPage
{
    public AvisosPage()
    {
        InitializeComponent();
    }

    public async void BtnVoltarFeed_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"//{nameof(FeedPage)}", false);
    }

    public async void BtnFeedPage_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"//{nameof(FeedPage)}", false);
    }

    public async void BtnPostPage_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"//{nameof(PostPage)}", false);
    }

    public async void BtnProfilePage_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"//{nameof(ProfilePage)}", false);
    }

    public void BtnAvisosPage_Clicked(object sender, EventArgs e)
    {
        // Já estamos em Avisos, nada a fazer.
    }

    public async void BtnEmBreve_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert("FisioNet", "Em breve.", "OK");
    }
}
