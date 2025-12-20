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

namespace WpfApp1
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void CalculateItog()
        {
            // 1. Получаем сумму счета
            if (!double.TryParse(SummChet.Text.Replace(',', '.'), out double summchet))
            {
                MessageBox.Show("Введите корректную сумму счета!\nПример: 100 или 100.50", "Ошибка ввода");
                SummChet.Focus();
                SummChet.SelectAll();
                return;
            }

            if (summchet < 0)
            {
                MessageBox.Show("Сумма счета не может быть отрицательной!", "Ошибка");
                SummChet.Focus();
                SummChet.SelectAll();
                return;
            }

            // 2. Получаем процент чаевых
            if (!int.TryParse(PercentChai.Text, out int percentchai))
            {
                MessageBox.Show("Введите корректный процент!\nПример: 10, 15, 20", "Ошибка ввода");
                PercentChai.Focus();
                PercentChai.SelectAll();
                return;
            }

            if (percentchai < 0 || percentchai > 100)
            {
                MessageBox.Show("Процент чаевых должен быть от 0 до 100!", "Ошибка");
                PercentChai.Focus();
                PercentChai.SelectAll();
                return;
            }

            // 3. Получаем количество человек
            if (!int.TryParse(KolvoPeople.Text, out int people))
            {
                MessageBox.Show("Введите корректное количество человек!\nПример: 1, 2, 3", "Ошибка ввода");
                KolvoPeople.Focus();
                KolvoPeople.SelectAll();
                return;
            }

            if (people < 1)
            {
                MessageBox.Show("Количество человек должно быть не меньше 1!", "Ошибка");
                KolvoPeople.Focus();
                KolvoPeople.SelectAll();
                return;
            }

            // 4. Расчеты
            double sumchai = summchet * percentchai / 100;
            double sumobch = summchet + sumchai;
            double nakazhdogo = sumobch / people;

            // 5. Вывод
            SummChai.Text = sumchai.ToString("F2") + " руб.";
            SummObsh.Text = sumobch.ToString("F2") + " руб.";
            SummKazd.Text = nakazhdogo.ToString("F2") + " руб.";
        }

        private void ResetResults()
        {
            SummChai.Text = "0.00 руб.";
            SummObsh.Text = "0.00 руб.";
            SummKazd.Text = "0.00 руб.";
        }

        private void Percent10_Click(object sender, RoutedEventArgs e)
        {
            PercentChai.Text = "10";
        }

        private void Percent15_Click(object sender, RoutedEventArgs e)
        {
            PercentChai.Text = "15";
        }

        private void Percent20_Click(object sender, RoutedEventArgs e)
        {
            PercentChai.Text = "20";
        }

        private void ClearAll_Click(object sender, RoutedEventArgs e)
        {
            SummChet.Text = "100";
            PercentChai.Text = "0";
            KolvoPeople.Text = "1";
            ResetResults();
        }

        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            CalculateItog();
        }
    }
}
