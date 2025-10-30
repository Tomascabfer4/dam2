using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _01_DataGrid
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataGridExample.ItemsSource = LoadCollectionData();
        }

        private List<Actor> LoadCollectionData()
        {
            List<Actor> actors = new List<Actor>();
            Actor actor1 = new Actor(1, "Johnny Deep", new DateTime(1963, 6, 9), 58, false);
            Actor actor2 = new Actor(2, "Leonardo DiCaprio", new DateTime(1974, 11, 11), 46, true);
            Actor actor3 = new Actor(3, "Robert Downey Jr.", new DateTime(1965, 4, 4), 56, false);
            actors.Add(actor1);
            actors.Add(actor2);
            actors.Add(actor3);
            return actors;



            /*
            Actor actor1 = new Actor();
            actor1.setID(1);
            actor1.setName("Johnny Deep");
            actor1.setDOB(new DateTime(1963, 6, 9));
            actor1.setAge(58);
            actor1.setWonOscar(false);
            actors.Add(actor1);
            Actor actor2 = new Actor();
            actor2.setID(2);
            actor2.setName("Leonardo DiCaprio");
            actor2.setDOB(new DateTime(1974, 11, 11));
            actor2.setAge(46);
            actor2.setWonOscar(true);
            actors.Add(actor2);
            Actor actor3 = new Actor();
            actor3.setID(3);
            actor3.setName("Robert Downey Jr.");
            actor3.setDOB(new DateTime(1965, 4, 4));
            actor3.setAge(56);
            actor3.setWonOscar(false);
            actors.Add(actor3);
            return actors;
            */
        }

    }
}