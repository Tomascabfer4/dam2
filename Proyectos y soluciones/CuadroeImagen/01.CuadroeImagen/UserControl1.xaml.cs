using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Ribbon;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _01.CuadroeImagen
{
    /// <summary>
    /// Interaction logic for UserControl1.xaml
    /// </summary>
    public partial class UserControl1 : UserControl
    {
        public UserControl1()
        {
            InitializeComponent();
        }

        private void tick_Checked(object sender, RoutedEventArgs e)
        {
            if (tick.IsChecked == true)
            {
                imagen.Visibility = Visibility.Visible;
            }
            else
            {
                imagen.Visibility = Visibility.Collapsed;
            }
        }
       
        
    }
   
}
