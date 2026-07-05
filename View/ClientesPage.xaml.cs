namespace CRUDMaui.View;

public partial class ClientesPage : ContentPage
{
    public ClientesPage()
    {
        InitializeComponent();
    }

    // Este es el método que se ejecutará al presionar el botón
    private async void OnAggClienteClicked(object sender, EventArgs e)
    {
        var page = App.Services.GetService<EditClientePage>();

        if (page != null)
        {
            await Navigation.PushAsync(page);
        }
        else
        {
            await DisplayAlert("Error", "No se pudo cargar la pantalla de registro. Verifica si la registraste en MauiProgram.cs", "OK");
        }
    }
}