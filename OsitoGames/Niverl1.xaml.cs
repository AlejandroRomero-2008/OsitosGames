namespace OsitoGames;

public partial class Niverl1 : ContentPage
{
    private bool respuestaCorrecta = false;

    public Niverl1()
	{
		InitializeComponent();
	}
    private async void ValidarRespuesta_Clicked(object sender, EventArgs e)
    {
        string respuesta = RespuestaEntry.Text?.Trim().ToUpper() ?? "";

        if (respuesta == "OSO")
        {
            respuestaCorrecta = true;
            await DisplayAlert("¡Correcto!", "Muy bien echo miniño bello.", "Continuar");
        }
        else
        {
            respuestaCorrecta = false;
            await DisplayAlert("Intenta otra vez", "Vamos no te rindas amor.", "Aceptar");
            RespuestaEntry.Text = "";
        }
    }

    private async void Siguiente_Clicked(object sender, EventArgs e)
    {
        if (!respuestaCorrecta)
        {
            await DisplayAlert("Espera", "Primero debes ordenar correctamente la palabra mi niño bello.", "Aceptar");
            return;
        }

        await Navigation.PushAsync(new Nivel2());
    }
    private async void Regresar_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}