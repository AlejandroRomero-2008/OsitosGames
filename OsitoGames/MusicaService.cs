using Plugin.Maui.Audio;

namespace OsitoGames;

public static class MusicaService
{
    private static IAudioPlayer? _musica;
    private static bool _musicaActiva;

    public static async Task IniciarAsync()
    {
        try
        {
            if (_musica == null)
            {
                Stream archivoMusica =
                    await FileSystem.OpenAppPackageFileAsync("musica.mp3");

                _musica = AudioManager.Current.CreatePlayer(archivoMusica);
                _musica.Loop = true;
            }

            _musica.Play();
            _musicaActiva = true;
        }
        catch
        {
            // La app funciona aunque todavía no hayas puesto musicc.mp3.
        }
    }

    public static async Task AlternarAsync()
    {
        if (_musica == null)
        {
            await IniciarAsync();
            return;
        }

        if (_musicaActiva)
        {
            _musica.Pause();
            _musicaActiva = false;
        }
        else
        {
            _musica.Play();
            _musicaActiva = true;
        }
    }
}