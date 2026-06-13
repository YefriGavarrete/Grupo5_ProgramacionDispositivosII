using First_App.Controllers;
using First_App.Models;
using System.Net.Mail;

namespace First_App.Views;

public partial class PageAddPersonas : ContentPage
{

	private PersonasController personasController;
	public PageAddPersonas()
	{
		InitializeComponent();
		personasController = new PersonasController();
	}

    public async Task GuardarDatos()
    {
        if (string.IsNullOrWhiteSpace(Nombre.Text) ||
           string.IsNullOrWhiteSpace(Apellido.Text) ||
           string.IsNullOrWhiteSpace(Correo.Text) ||
           string.IsNullOrWhiteSpace(Telefono.Text))
        {
            await DisplayAlert("Advertencia", "Debe completar todos los campos.", "OK");
            return;
        }
        string correo = Correo.Text.Trim();

        if (!MailAddress.TryCreate(correo, out var direccion) || direccion.Address != correo)
        {
            await DisplayAlert("Advertencia", "Ingrese un correo electronico valido.", "OK");
            return;
        }
        Personas person = new()
        {
            Nombre = Nombre.Text.Trim(),
            Apellido = Apellido.Text.Trim(),
            FechaNacimiento = FechaNacimiento.Date ?? DateTime.Now,
            Correo = correo,
            Telefono = Telefono.Text.Trim()
        };
        await personasController.GuardarPersonas(person);
        await DisplayAlert("Informacion", "Registro Guardado", "OK");
        await Navigation.PushAsync(new ListarPersonas());

    }
    

    void LimpiarDatos()
    {
        Nombre.Text = string.Empty;
        Apellido.Text = string.Empty;
        FechaNacimiento.Date = DateTime.Now;
        Correo.Text = string.Empty;
        Telefono.Text = string.Empty;
        Nombre.Focus();

    }

    private async void btnguardar_clicked(object sender, EventArgs e)
	{
        await GuardarDatos();

    }

	private void btnLimpiar_clicked(object sender, EventArgs e)
    {
        LimpiarDatos();
    }

    private async void btnListarPersonas_clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ListarPersonas());
    }
}

