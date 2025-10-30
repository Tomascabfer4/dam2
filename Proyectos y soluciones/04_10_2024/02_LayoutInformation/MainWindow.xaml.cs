using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _02_LayoutInformation
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, RoutedEventArgs e)
        {
            CalculaArea(circulo, textBlock1);
        }

        private void CalculaArea(FrameworkElement element, TextBlock resultTextBlock)
        {
            Rect layoutSlot = LayoutInformation.GetLayoutSlot(element);
            double layoutSlotWithCm = layoutSlot.Width * 2.54 / 96;
            double layoutSlotHeightCm = layoutSlot.Height * 2.54 / 96;
            double layoutSlotArea = (layoutSlotWithCm * layoutSlotHeightCm) / 100;

            Geometry layoutClip = LayoutInformation.GetLayoutClip(element);
            double layoutClipWidthCm = layoutClip != null ? layoutClip.Bounds.Width * 2.54 / 96 : 0;
            double layoutClipHeightCm = layoutClip != null ? layoutClip.Bounds.Height * 2.54 / 96 : 0;
            double layoutClipArea = (layoutClipWidthCm * layoutClipHeightCm) / 100;

            resultTextBlock.Text = $"LayoutSlot Width: {layoutSlotWithCm:F2} cm \n" +
                $"LayoutSlot Height: {layoutSlotHeightCm:F2} cm \n" +
                $"LayoutClip Width: {layoutClipWidthCm:F2} cm \n" +
                $"LayoutClip Height: {layoutClipHeightCm:F2} cm \n" +
                $"Area del LayoutSlot: {layoutSlotArea:F2} dm2 \n" +
                $"Area del LayoutClip: {layoutClipArea:F2} dm2 \n";
        }
    }
}