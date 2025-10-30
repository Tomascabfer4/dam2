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

namespace _02_CreacionGridDinamico
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Grid DynamicGrid = new Grid();
        Grid maingrid = new Grid();

        public MainWindow()
        {
            InitializeComponent();
            CreateDynamicWPFGrid();
        }

        private void CreateDynamicWPFGrid()
        {
            RowDefinition fila1 = new RowDefinition();
            RowDefinition fila2 = new RowDefinition();
            fila1.Height = new GridLength(500);
            maingrid.RowDefinitions.Add(fila1);
            maingrid.RowDefinitions.Add(new RowDefinition());
            maingrid.RowDefinitions.Add(fila2);
            maingrid.RowDefinitions.Add(new RowDefinition());


            // Creamos el grid interno

            DynamicGrid.Width = 400;
            DynamicGrid.HorizontalAlignment = HorizontalAlignment.Left;
            DynamicGrid.VerticalAlignment = VerticalAlignment.Top;
            DynamicGrid.Background = new SolidColorBrush(Colors.LightSteelBlue);
            // Creamos columnas
            ColumnDefinition gridCol1 = new ColumnDefinition();
            ColumnDefinition gridCol2 = new ColumnDefinition();
            ColumnDefinition gridCol3 = new ColumnDefinition();
            DynamicGrid.ColumnDefinitions.Add(gridCol1);
            DynamicGrid.ColumnDefinitions.Add(gridCol2);
            DynamicGrid.ColumnDefinitions.Add(gridCol3);
            // Creamos filas
            RowDefinition gridRow1 = new RowDefinition();
            gridRow1.Height = new GridLength(25);
            RowDefinition gridRow2 = new RowDefinition();
            gridRow2.Height = new GridLength(25);
            RowDefinition gridRow3 = new RowDefinition();
            gridRow3.Height = new GridLength(25);
            RowDefinition gridRow4 = new RowDefinition();
            gridRow4.Height = new GridLength(25);
            RowDefinition gridRow5 = new RowDefinition();
            gridRow5.Height = new GridLength(25);
            RowDefinition gridRow6 = new RowDefinition();
            gridRow6.Height = new GridLength(25);
            DynamicGrid.RowDefinitions.Add(gridRow1);
            DynamicGrid.RowDefinitions.Add(gridRow2);
            DynamicGrid.RowDefinitions.Add(gridRow3);
            DynamicGrid.RowDefinitions.Add(gridRow4);
            DynamicGrid.RowDefinitions.Add(gridRow5);
            DynamicGrid.RowDefinitions.Add(gridRow6);
            // Añadimos primera columna
            TextBlock txtBlock1 = new TextBlock();
            txtBlock1.Text = "Model Name";
            txtBlock1.FontSize = 14;
            txtBlock1.FontWeight = FontWeights.Bold;
            txtBlock1.Foreground = new SolidColorBrush(Colors.Green);
            txtBlock1.VerticalAlignment = VerticalAlignment.Top;
            Grid.SetRow(txtBlock1, 0);
            Grid.SetColumn(txtBlock1, 0);
            // Añadimos segunda columna
            TextBlock txtBlock2 = new TextBlock();
            txtBlock2.Text = "OS";
            txtBlock2.FontSize = 14;
            txtBlock2.FontWeight = FontWeights.Bold;
            txtBlock2.Foreground = new SolidColorBrush(Colors.Green);
            txtBlock2.VerticalAlignment = VerticalAlignment.Top;
            Grid.SetRow(txtBlock2, 0);
            Grid.SetColumn(txtBlock2, 1);
            // Añadimos tercera columna
            TextBlock txtBlock3 = new TextBlock();
            txtBlock3.Text = "Company";
            txtBlock3.FontSize = 14;
            txtBlock3.FontWeight = FontWeights.Bold;
            txtBlock3.Foreground = new SolidColorBrush(Colors.Green);
            txtBlock3.VerticalAlignment = VerticalAlignment.Top;
            Grid.SetRow(txtBlock3, 0);
            Grid.SetColumn(txtBlock3, 2);
            //// Añadimos las columnas al grid
            DynamicGrid.Children.Add(txtBlock1);
            DynamicGrid.Children.Add(txtBlock2);
            DynamicGrid.Children.Add(txtBlock3);
            // Creamos primera fila
            TextBlock authorText = new TextBlock();
            authorText.Text = "iPhone 12";
            authorText.FontSize = 12;
            Grid.SetRow(authorText, 1);
            Grid.SetColumn(authorText, 0);
            TextBlock ageText = new TextBlock();
            ageText.Text = "ios 14";
            ageText.FontSize = 12;
            Grid.SetRow(ageText, 1);
            Grid.SetColumn(ageText, 1);
            TextBlock bookText = new TextBlock();
            bookText.Text = " Apple ";
            bookText.FontSize = 12;
            Grid.SetRow(bookText, 1);
            Grid.SetColumn(bookText, 2);
            // Añadimos primera fila al grid
            DynamicGrid.Children.Add(authorText);
            DynamicGrid.Children.Add(ageText);
            DynamicGrid.Children.Add(bookText);
            // Creamos segunda fila
            authorText = new TextBlock();
            authorText.Text = "Note 20";
            authorText.FontSize = 12;
            Grid.SetRow(authorText, 2);
            Grid.SetColumn(authorText, 0);
            ageText = new TextBlock();
            ageText.Text = "Android";
            ageText.FontSize = 12;
            Grid.SetRow(ageText, 2);
            Grid.SetColumn(ageText, 1);
            bookText = new TextBlock();
            bookText.Text = "Samsung";
            bookText.FontSize = 12;
            Grid.SetRow(bookText, 2);
            Grid.SetColumn(bookText, 2);
            // Añadimos segunda fila al grid
            DynamicGrid.Children.Add(authorText);
            DynamicGrid.Children.Add(ageText);
            DynamicGrid.Children.Add(bookText);
            // Creamos la tercera fila 
            authorText = new TextBlock();
            authorText.Text = "BlackBerry Bold 9000";
            authorText.FontSize = 12;
            Grid.SetRow(authorText, 3);
            Grid.SetColumn(authorText, 0);
            ageText = new TextBlock();
            ageText.Text = "BlackBerry 0S 6";
            ageText.FontSize = 12;
            Grid.SetRow(ageText, 3);
            Grid.SetColumn(ageText, 1);
            bookText = new TextBlock();
            bookText.Text = "BlackBerry";
            bookText.FontSize = 12;
            Grid.SetRow(bookText, 3);
            Grid.SetColumn(bookText, 2);
            // Añadimos la tercera fila al grid
            DynamicGrid.Children.Add(authorText);
            DynamicGrid.Children.Add(ageText);
            DynamicGrid.Children.Add(bookText);
            // Creamos las cuarta fila 
            authorText = new TextBlock();
            authorText.Text = "Nokia Lumia 630";
            authorText.FontSize = 12;
            Grid.SetRow(authorText, 4);
            Grid.SetColumn(authorText, 0);
            ageText = new TextBlock();
            ageText.Text = "Windows 8.1";
            ageText.FontSize = 12;
            Grid.SetRow(ageText, 4);
            Grid.SetColumn(ageText, 1);
            bookText = new TextBlock();
            bookText.Text = "Nokia";
            bookText.FontSize = 12;
            Grid.SetRow(bookText, 4);
            Grid.SetColumn(bookText, 2);
            // Añadimos cuarta fila al grid
            DynamicGrid.Children.Add(authorText);
            DynamicGrid.Children.Add(ageText);
            DynamicGrid.Children.Add(bookText);
            // Creamos la quinta fila 
            authorText = new TextBlock();
            authorText.Text = "Sony Ericcson Walkman";
            authorText.FontSize = 12;
            Grid.SetRow(authorText, 5);
            Grid.SetColumn(authorText, 0);
            ageText = new TextBlock();
            ageText.Text = "Symbian";
            ageText.FontSize = 12;
            Grid.SetRow(ageText, 5);
            Grid.SetColumn(ageText, 1);
            bookText = new TextBlock();
            bookText.Text = "Sony Ericsson";
            bookText.FontSize = 12;
            Grid.SetRow(bookText, 5);
            Grid.SetColumn(bookText, 2);
            // Añadimos quinta fila al grid
            DynamicGrid.Children.Add(authorText);
            DynamicGrid.Children.Add(ageText);
            DynamicGrid.Children.Add(bookText);
            //Creamos el dockpanel;
            DockPanel dockPanelbotones = new DockPanel();
            dockPanelbotones.Height = 20;
            dockPanelbotones.HorizontalAlignment = HorizontalAlignment.Stretch;
            dockPanelbotones.VerticalAlignment = VerticalAlignment.Bottom;
            dockPanelbotones.LastChildFill = false;
            // Creamos los botones de abajo
            Button buttonanadefila = new Button();
            buttonanadefila.Width = 145;
            buttonanadefila.Content = "Añade Fila";
            buttonanadefila.HorizontalAlignment = HorizontalAlignment.Stretch;
            Button buttonquitafila = new Button();
            buttonquitafila.Width = 145;
            buttonquitafila.Content = "Quita Fila";
            buttonquitafila.HorizontalAlignment = HorizontalAlignment.Stretch;
            Button buttonanadecolum = new Button();
            buttonanadecolum.Width = 145;
            buttonanadecolum.Content = "Añade Columna";
            buttonanadecolum.HorizontalAlignment = HorizontalAlignment.Stretch;
            Button buttonquitacolum = new Button();
            buttonquitacolum.Width = 145;
            buttonquitacolum.Content = "Quita Columna";
            buttonquitacolum.HorizontalAlignment = HorizontalAlignment.Stretch;
            // Añadimos los botones al grid

            DockPanel.SetDock(buttonanadefila, Dock.Left);
            DockPanel.SetDock(buttonquitafila, Dock.Left);
            DockPanel.SetDock(buttonanadecolum, Dock.Left);
            DockPanel.SetDock(buttonquitacolum, Dock.Left);
            dockPanelbotones.Children.Add(buttonanadefila);
            dockPanelbotones.Children.Add(buttonquitafila);
            dockPanelbotones.Children.Add(buttonanadecolum);
            dockPanelbotones.Children.Add(buttonquitacolum);

            //Añadimos el grid interno al grid principal
            Grid.SetRow(DynamicGrid, 0);
            maingrid.Children.Add(DynamicGrid);

            //Añadimos el dockpanel al grid principal
            Grid.SetRow(dockPanelbotones, 1);
            maingrid.Children.Add(dockPanelbotones);

            // Mostramos el grid en la ventana 
            RootWindow.Content = maingrid;



        }

    }
}