using Microsoft.Extensions.DependencyInjection;

namespace OsitoGames
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = new Window(new NavigationPage(new Inicio()));

            window.Created += async (s, e) =>
            {
                await MusicaService.IniciarAsync();
            };

            return window;
        }
    }
}