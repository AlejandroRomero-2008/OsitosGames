namespace OsitoGames;

public partial class Inicio : ContentPage
{
    public Inicio()
    {
        InitializeComponent();
    }

    private async void OnPlayClicked(object sender, EventArgs e)
    {
        try
        {
            var juego = new Niverl1();

            // Quita la barra y la flecha de volver en la pantalla del juego.
            NavigationPage.SetHasNavigationBar(juego, false);

            await Navigation.PushAsync(juego, false);

            //// Elimina la portada del historial: ya no podrá volver a poki.
            //Navigation.RemovePage(this);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error al abrir Nivel 1", ex.Message, "OK");
        }
    }

    private async void OnMusicClicked(object sender, EventArgs e)
    {
        await MusicaService.AlternarAsync();
    }
}