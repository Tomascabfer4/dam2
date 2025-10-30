using System.Configuration;
using System.Data;
using System.Windows;

namespace Ejercicio01
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            Autor autor = new Autor("Tomy", 20, "Programacion");
            this.Properties["CurrentAutor"] = autor;
        }
    }

}
