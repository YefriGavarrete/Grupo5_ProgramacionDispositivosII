using Microsoft.Extensions.DependencyInjection;

namespace First_App
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new Views.PageAddPersonas());


        }

    }
}