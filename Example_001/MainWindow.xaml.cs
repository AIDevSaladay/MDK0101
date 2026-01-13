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

namespace Example_001
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        int clickCount = 0;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void HelloButton_Click(object sender, RoutedEventArgs e)
        {
            clickCount++;
            resultText.Text = $"Кнопка нажата {clickCount} раз!";

            if (clickCount % 2 == 0)
                resultText.Foreground = System.Windows.Media.Brushes.Green;
            else
                resultText.Foreground = System.Windows.Media.Brushes.Red;

            helloButton.Content = $"Нажато: {clickCount}";
        }
    }
}