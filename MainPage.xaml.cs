using CRUDMaui.View;

namespace CRUDMaui
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        // Evento para el botón de Productos
        private async void OnClicked(object sender, EventArgs e)
        {
            var page = App.Services.GetService<ProductosPage>();
            await Navigation.PushAsync(page);
        }

        // NUEVO: Evento para el botón de Clientes
        private async void OnClientesClicked(object sender, EventArgs e)
        {
            var page = App.Services.GetService<ClientesPage>();
            await Navigation.PushAsync(page);
        }
    }
}