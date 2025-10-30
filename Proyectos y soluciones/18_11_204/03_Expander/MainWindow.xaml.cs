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

namespace _03_Expander
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            //CreateDynamicExpander();
        }

        private void CreateDynamicExpander()
        {
            Expander dynamicExpander = new Expander();
            dynamicExpander.Header = "Dynamic Expander";
            dynamicExpander.HorizontalAlignment = HorizontalAlignment.Left;
            dynamicExpander.Background = new SolidColorBrush(Colors.Lavender);
            dynamicExpander.Width = 250;
            dynamicExpander.IsExpanded = false;
            dynamicExpander.Content = "This is a dynamic expander";
            RootGrid.Children.Add(dynamicExpander);
        }
    }
}