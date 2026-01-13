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

namespace Example_002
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

        private void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            string name = nameTextBox.Text;

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введите имя!", "Ошибка",
                               MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBox.Show($"Привет, {name}! Добро пожаловать в WPF!",
                           "Приветствие",
                           MessageBoxButton.OK, MessageBoxImage.Information);

            statusText.Text = $"Последнее действие: приветствие для {name}";
        }

        private void MessageBoxes()
        {
            // Простое сообщение
            MessageBox.Show("Простое сообщение");

            // Сообщение с заголовком и иконкой
            MessageBox.Show("Текст сообщения", "Заголовок",
                            MessageBoxButton.OK, MessageBoxImage.Information);

            // Сообщение с выбором
            MessageBoxResult result = MessageBox.Show(
                "Вы действительно хотите выйти?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                // Действие при подтверждении
                statusText.Text = "Пользователь выбрал Да";
            }
            else
            {
                statusText.Text = "Пользователь выбрал Нет";
            }

            // Сообщение с тремя кнопками
            result = MessageBox.Show(
                "Сохранить изменения?",
                "Сохранение",
                MessageBoxButton.YesNoCancel,
                MessageBoxImage.Warning);

            switch (result)
            {
                case MessageBoxResult.Yes:
                    // Сохранить
                    break;
                case MessageBoxResult.No:
                    // Не сохранять
                    break;
                case MessageBoxResult.Cancel:
                    // Отмена
                    break;
            }
        }
    }
}