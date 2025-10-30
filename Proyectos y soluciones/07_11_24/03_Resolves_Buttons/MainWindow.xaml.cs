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

namespace _03_Resolves_Buttons
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            CrearBotones();
        }


        private void CrearBotones()
        {
            //Se crea el grid.
            Grid RootLayout = new Grid();
            RootLayout.Width = 800;
            RootLayout.Height = 450;

            // Button with string content
            Button helloButton = new Button();
            helloButton.Margin = new Thickness(10, 10, 0, 0);
            helloButton.Height = 50;
            helloButton.Width = 100;
            helloButton.Content = "Hello XAML";
            helloButton.HorizontalAlignment = HorizontalAlignment.Left;
            helloButton.VerticalAlignment = VerticalAlignment.Top;
            // Button with a UIElement 
            Button buttonWithRectangle = new Button();
            buttonWithRectangle.Height = 80;
            buttonWithRectangle.Height = 60;
            buttonWithRectangle.Margin = new Thickness(10, 150, 0, 0);
            helloButton.HorizontalAlignment = HorizontalAlignment.Left;
            helloButton.VerticalAlignment = VerticalAlignment.Center;
            // Create a Rectangle
            Rectangle greenRectangle = new Rectangle();
            greenRectangle.Height = 60;
            greenRectangle.Width = 120;
            greenRectangle.Fill = Brushes.Green;
            // Set Rectangle as Button.Content
            buttonWithRectangle.Content = greenRectangle;
            // Button with a Container, StackPanel
            Button buttonWithStackPanel = new Button();
            buttonWithStackPanel.Margin = new Thickness(10, 10, 350, 310);
            // Create a StackPanel and set its orientation to horizontal
            StackPanel stackPanel = new StackPanel();
            stackPanel.Orientation = Orientation.Horizontal;
            // Create an Ellipse
            Ellipse redEllipse = new Ellipse();
            redEllipse.Width = 60;
            redEllipse.Height = 60;
            redEllipse.Fill = Brushes.Red;
            // Add to StackPanel
            stackPanel.Children.Add(redEllipse);
            // Create a TextBlock
            TextBlock textBlock1 = new TextBlock();
            textBlock1.TextAlignment = TextAlignment.Left;
            textBlock1.Text = "Red Circle";
            // Add to StackPanel
            stackPanel.Children.Add(textBlock1);
            // Create a TextBlock
            TextBlock space = new TextBlock();
            space.TextAlignment = TextAlignment.Center;
            space.Text = " ";
            // Add to StackPanel 
            stackPanel.Children.Add(space);
            // Create a Rectangle
            Rectangle greenRectangle2 = new Rectangle();
            greenRectangle2.Height = 60;
            greenRectangle2.Width = 120;
            greenRectangle2.Fill = Brushes.Green;
            // Add to StackPanel
            stackPanel.Children.Add(greenRectangle2);
            // Create a TextBlock
            TextBlock textBlock2 = new TextBlock();
            textBlock2.TextAlignment = TextAlignment.Left;
            textBlock2.Text = "Green Rectangle";
            // Add to StackPanel
            stackPanel.Children.Add(textBlock2);

            // Set StackPaenl as Button.Content
            buttonWithStackPanel.Content = stackPanel;

            // Add dynamic button controls to the 
            RootLayout.Children.Add(helloButton);
            RootLayout.Children.Add(buttonWithRectangle);
            RootLayout.Children.Add(buttonWithStackPanel);

            this.Content = RootLayout;
        }

    }
}