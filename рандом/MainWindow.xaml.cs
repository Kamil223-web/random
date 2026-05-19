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
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace GuessNumberApp
{
    public partial class MainWindow : Window
    {
        private int secretNumber;
        private int attempts;
        private Random random = new Random();

        public MainWindow()
        {
            InitializeComponent();
            StartNewGame();
        }

        private void StartNewGame()
        {
            secretNumber = random.Next(1, 101);
            attempts = 0;
            ResultTextBlock.Text = "Игра началась!";
            AttemptsTextBlock.Text = "Попыток: 0";
            GuessTextBox.Text = "";
        }

        private void CheckButton_Click(object sender, RoutedEventArgs e)
        {
            int userNumber;

            if (!int.TryParse(GuessTextBox.Text, out userNumber))
            {
                ResultTextBlock.Text = "Введите число!";
                return;
            }

            attempts++;
            AttemptsTextBlock.Text = $"Попыток: {attempts}";

            if (userNumber < secretNumber)
            {
                ResultTextBlock.Text = "Загаданное число больше";
            }
            else if (userNumber > secretNumber)
            {
                ResultTextBlock.Text = "Загаданное число меньше";
            }
            else
            {
                ResultTextBlock.Text = $"Верно! Вы угадали за {attempts} попыток!";
            }
        }

        private void NewGameButton_Click(object sender, RoutedEventArgs e)
        {
            StartNewGame();
        }
    }
}
