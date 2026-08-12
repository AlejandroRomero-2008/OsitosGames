namespace OsitoGames;

public partial class Nivel3 : ContentPage
{
    private class Ejercicio
    {
        public string Nombre { get; set; }
        public string Texto { get; set; }
        public int Resultado { get; set; }
    }

    private readonly List<Ejercicio> ejercicios;
    private int indiceActual = 0;

    public Nivel3()
	{
		InitializeComponent();
        ejercicios = new List<Ejercicio>
        {
            new Ejercicio { Nombre = "Suma",           Texto = "🍎🍎🍎 + 🍎🍎 =", Resultado = 5 },
            new Ejercicio { Nombre = "Resta",          Texto = "🍎🍎🍎🍎 - 🍎 =", Resultado = 3 },
            new Ejercicio { Nombre = "Multiplicación", Texto = "🍎🍎  x  🍎🍎🍎 =",   Resultado = 6 }
        };

        MostrarEjercicio();
    }
    private void MostrarEjercicio()
    {
        var ejercicio = ejercicios[indiceActual];
        OperacionLabel.Text = ejercicio.Nombre;
        ManzanasLabel.Text = ejercicio.Texto;
        RespuestaEntry.Text = "";
        ActualizarIndicador();
    }

    private void ActualizarIndicador()
    {
        Punto1.Color = indiceActual == 0 ? Color.FromArgb("#18BFDC") : Color.FromArgb("#D8DDE2");
        Punto2.Color = indiceActual == 1 ? Color.FromArgb("#18BFDC") : Color.FromArgb("#D8DDE2");
        Punto3.Color = indiceActual == 2 ? Color.FromArgb("#18BFDC") : Color.FromArgb("#D8DDE2");
    }

    private async void ValidarRespuesta_Clicked(object sender, EventArgs e)
    {
        string respuesta = RespuestaEntry.Text?.Trim() ?? "";
        var ejercicio = ejercicios[indiceActual];

        if (int.TryParse(respuesta, out int numero) && numero == ejercicio.Resultado)
        {
            if (indiceActual < ejercicios.Count - 1)
            {
                indiceActual++;
                await DisplayAlert("¡Correcto!", "Vamos con el siguiente ejercicio amor.", "Continuar");
                MostrarEjercicio();
            }
            else
            {
                await DisplayAlert("¡Felicidades!", "Completaste el Nivel 3. ¡Muy bien hecho mi niño bello! 🎉", "Terminar");
            }
        }
        else
        {
            await DisplayAlert("Intenta otra vez", "Cuenta bien las manzanas mi niño bello y vuelve a intentarlo.", "Aceptar");
            RespuestaEntry.Text = "";
        }
    }

    private async void Regresar_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
    private async void Casita_Clicked(object sender, EventArgs e)
    {
        var nivel1 = new Niverl1();

        NavigationPage.SetHasNavigationBar(nivel1, false);

        await Navigation.PushAsync(nivel1);
    }
}