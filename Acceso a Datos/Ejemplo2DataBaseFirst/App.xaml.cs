using Ejemplo2DataBaseFirst.Models;
using Microsoft.EntityFrameworkCore;
using System.Configuration;
using System.Data;
using System.Windows;

namespace Ejemplo2DataBaseFirst
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static Ejemplo2databasefirstContext DbContext { get; private set; }
        protected override void OnStartup(StartupEventArgs e)
        {

            var optionsBuilder = new DbContextOptionsBuilder<Ejemplo2databasefirstContext>();

            optionsBuilder.UseMySql(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString, new MySqlServerVersion(new Version(8, 0, 25))); // Cambia la versión de MySQL según tu caso 

            DbContext = new Ejemplo2databasefirstContext(optionsBuilder.Options);

            base.OnStartup(e);

        }
    }

}
