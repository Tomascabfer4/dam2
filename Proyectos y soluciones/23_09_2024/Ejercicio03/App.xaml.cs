using System.Configuration;
using System.Data;
using System.Windows;

namespace Ejercicio03
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            bool fullScreen = false;
            foreach (string arg in e.Args)
            {
                if (arg == "")
                    fullScreen = true;
            }
            this.Properties["Login"] = "alumno";
            this.Properties["Password"] = "pwd";
            Window SecondWindow = new Window();
            if (fullScreen)
            {
                SecondWindow.WindowState = WindowState.Minimized;
            }
            SecondWindow.Top = 100;
            SecondWindow.Left = 700;
            SecondWindow.Title = "Segunda Ventana";
            SecondWindow.Height = 300;
            SecondWindow.Width = 300;
            SecondWindow.Show();
        }
    }

}
