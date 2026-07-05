using CRUDMaui.Data;
using CRUDMaui.Models;

namespace CRUDMaui.View;

public partial class EditClientePage : ContentPage
{
    private readonly appContext _context;

    // Pasamos el contexto de la base de datos por el constructor
    public EditClientePage(appContext context)
    {
        InitializeComponent();
        _context = context;
    }

    private async void OnGuardarClicked(object sender, EventArgs e)
    {
        // 1. VALIDACIÓN: Verificar que los campos no estén vacíos o con espacios blancos
        if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
            string.IsNullOrWhiteSpace(txtApellido.Text) ||
            string.IsNullOrWhiteSpace(txtTelefono.Text) ||
            string.IsNullOrWhiteSpace(txtEmail.Text))
        {
            // Bloquea el guardado y avisa al usuario
            await DisplayAlert("Campos Obligatorios", "Por favor, llene todos los campos antes de guardar la información.", "OK");
            return;
        }

        // 2. CREACIÓN: Si pasa las validaciones, creamos el objeto cliente
        var nuevoCliente = new Cliente
        {
            Nombre = txtNombre.Text.Trim(),
            Apellido = txtApellido.Text.Trim(),
            Telefono = txtTelefono.Text.Trim(),
            Email = txtEmail.Text.Trim(),
            estado = swEstado.IsToggled
        };

        try
        {
            // 3. BASE DE DATOS: Guardar en SQL Server
            _context.Clientes.Add(nuevoCliente);
            await _context.SaveChangesAsync();

            await DisplayAlert("Éxito", "Cliente guardado correctamente.", "OK");

            // Regresar a la pantalla anterior (la tabla)
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"No se pudo guardar: {ex.Message}", "OK");
        }
    }
}