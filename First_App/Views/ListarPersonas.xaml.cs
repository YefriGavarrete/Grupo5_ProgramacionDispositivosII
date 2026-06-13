using First_App.Controllers;
using First_App.Models;

namespace First_App.Views;

public partial class ListarPersonas : ContentPage
{

	PersonasController personasController;
	public ListarPersonas()
	{
		InitializeComponent();
		personasController = new PersonasController();
	}
    
	public async void ListaPersonas_Tapped(object sender, ItemTappedEventArgs e)
	{

		if (e.Item is Personas personas)
		{
            await Navigation.PushAsync(new EditarPersona(personas));
        }
		ListaPersonas.SelectedItem = null;

    }

    private async void Eliminar_Clicked(object sender, EventArgs e)
    {
        if (sender is MenuItem menuItem && menuItem.CommandParameter is Personas persona)
        {
            bool confirmar = await DisplayAlert("Confirmar", "Desea eliminar este registro?", "Si", "No");

            if (confirmar)
            {
                await personasController.EliminarPersonas(persona);
                await DisplayAlert("Informacion", "Registro eliminado", "OK");
                await CargarPersonas();
            }
        }
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CargarPersonas();
    }

    private async Task CargarPersonas()
    {
        var lista = await personasController.ObtenerPersonas();
        ListaPersonas.ItemsSource = lista;
    }

}
