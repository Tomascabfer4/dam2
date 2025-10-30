using System.Security.Cryptography;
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

namespace _02_DatePicker
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            SetDisplayDates();
            setFirstDayOfWeek(DayOfWeek.Sunday);
        }


        private void SetDisplayDates()
        {
            DatePickerExample.DisplayDate = new DateTime(2024, 11, 2);
            DatePickerExample.DisplayDateStart = new DateTime(2024, 11, 1);
            DatePickerExample.DisplayDateEnd = new DateTime(2024, 11, 10);
        }

        private void setFirstDayOfWeek(DayOfWeek dia)
        {
            DatePickerExample.FirstDayOfWeek = dia;
            DatePickerExample.IsTodayHighlighted = true;

        }


    }
}