using First_App.Controllers;
using First_App.Models;
using System.Net.Mail;

namespace First_App.Views;

public partial class EditarPersona : ContentPage
{

    Personas personaActualizar;
    PersonasController personasController;
	public EditarPersona(Personas personas)
	{
		InitializeComponent();
        personasController = new PersonasController();
        personaActualizar = personas;
        Nombre.Text = personaActualizar.Nombre;
        Apellido.Text = personaActualizar.Apellido;
        FechaNacimiento.Date = personaActualizar.FechaNacimiento;
        Correo.Text = personaActualizar.Correo;
        Telefono.Text = personaActualizar.Telefono;
    }



    public async void ActualizarDatos()
    { 
        if (string.IsNullOrEmpty(Nombre.Text) ||
          string.IsNullOrEmpty(Apellido.Text) ||
          string.IsNullOrEmpty(Telefono.Text) ||
          string.IsNullOrEmpty(Correo.Text))
        {
            await DisplayAlert("Advertencia", "Debe Llenar todos los campos", "OK");
            return;
        }
        string correo = Correo.Text.Trim();

        if (!MailAddress.TryCreate(correo, out var direccion) || direccion.Address != correo)
        {
            await DisplayAlert("Advertencia", "Ingrese un correo electronico Valido-", "OK");
            return;
        }

        personaActualizar.Nombre = Nombre.Text.Trim();
        personaActualizar.Apellido = Apellido.Text.Trim();
        personaActualizar.FechaNacimiento = FechaNacimiento.Date ?? DateTime.Now;
        personaActualizar.Correo = correo;
        personaActualizar.Telefono = Telefono.Text.Trim();

        await personasController.ActualizarPersonas(personaActualizar);
        await DisplayAlert("Información", "Su registro ha sido Actualizado exitosamente", "OK");
        await Navigation.PopAsync();
    }

    private async void btnActualizar_clicked(object sender, EventArgs e)
    {
        ActualizarDatos();

    
    }
}
