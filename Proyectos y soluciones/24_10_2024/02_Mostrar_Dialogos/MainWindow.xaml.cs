using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _02_Mostrar_Dialogos
{
    /// <summary>
    /// Lógica de interacción para MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void simple_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Simple MessageBox");
        }

        private void withTitle_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Simple MessageBox With Title", "Title");
        }

        private void WithOwner_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(this, "MessageBox With Owner");
        }

        private void OpenFileDialog_Click(object sender, RoutedEventArgs e)
        {
            // Create OpenFileDialog
            Microsoft.Win32.OpenFileDialog dlg = new Microsoft.Win32.OpenFileDialog();

            // Set filter for file extension and default file extension
            dlg.DefaultExt = ".txt";
            dlg.Filter = "Text documents (.txt)|*.txt";

            // Display OpenFileDialog by calling ShowDialog method
            Nullable<bool> result = dlg.ShowDialog();

            // Get the selected file name and display in a TextBox
            if (result == true)
            {
                // Open document
                string filename = dlg.FileName;
                MessageBox.Show(filename);
            }
        }

        private void SaveFileDialog_Click(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.SaveFileDialog dlg = new Microsoft.Win32.SaveFileDialog();
            dlg.DefaultExt = ".txt";
            dlg.Filter = "Text documents (.txt)|*.txt";
            if (dlg.ShowDialog() == true)
            {
                string filename = dlg.FileName;
            }

        }

        private void PrintDialog_Click(object sender, RoutedEventArgs e)
        {
            System.Windows.Controls.PrintDialog dlg = new System.Windows.Controls.PrintDialog();
            dlg.PageRangeSelection = PageRangeSelection.AllPages;
            dlg.UserPageRangeEnabled = true;
            Nullable<bool> result = dlg.ShowDialog();
            if (result == true)
            {
                // Print document
            }
        }

        private void withTitleYesNo_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Do you want to close this window?",
                "Confirmation", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                //Se cierra la ventana
            }
            else
            {
                //Se cierra y muestra un mensaje indicandolo
                MessageBox.Show("You pressed no");
            }

        }

        private void withTitleYesNoCancel_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Do you want to close this window ? ",
            "Confirmation", MessageBoxButton.YesNoCancel);
            if (result == MessageBoxResult.Yes)
            {
                // Yes code here
            }
            else if (result == MessageBoxResult.No)
            {
                // No code here
            }
            else
            {
                // Cancel code here
            }
        }

        private void withTitleYesNoIcon_Click(object sender, RoutedEventArgs e)
        {
            string message = "Are you sure?";
            string caption = "Confirmation";
            MessageBoxButton buttons = MessageBoxButton.YesNo;
            MessageBoxImage icon = MessageBoxImage.Question;
            if (MessageBox.Show(message, caption, buttons, icon) == MessageBoxResult.OK)
            {
                // OK code here
            }
            else
            {
                // Cancel code here
            }
        }

        private void withTitleYesNoCanceliconOk_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(this, "If you close this window, all data will be lost.",
            "Confirmation", MessageBoxButton.OKCancel, MessageBoxImage.Warning);
            if (result == MessageBoxResult.OK)
            {
                // Yes code here
            }
            else
            {
                // No code here
            }
        }
    }
}
