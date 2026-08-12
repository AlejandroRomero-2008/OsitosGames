namespace OsitoGames;

public partial class Nivel2 : ContentPage
{
    private bool respuestaCorrecta = false;
    public Nivel2()
	{
		InitializeComponent();
	}
    private async void ValidarRespuesta_Clicked(object sender, EventArgs e)
    {
        string respuesta = LetraFaltanteEntry.Text?.Trim().ToUpper() ?? "";

        if (respuesta == "S")
        {
            respuestaCorrecta = true;
            await DisplayAlert("¡Correcto!", "La palabra esta completa OSO.", "Continuar");
        }
        else
        {
            respuestaCorrecta = false;
            await DisplayAlert("Intenta otra vez", "Piensa qué letra amor", "Aceptar");
            LetraFaltanteEntry.Text = "";
        }
    }
    private async void Regresar_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
    private async void Siguiente_Clicked(object sender, EventArgs e)
    {
        if (!respuestaCorrecta)
        {
            await DisplayAlert("Espera", "Tranquilo amor, primero tienes que completar la palabra.", "Aceptar");
            return;
        }

        await Navigation.PushAsync(new Nivel3());
    }
}