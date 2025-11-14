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

        public string currentOperator = "";
        public bool isFirstNumber = true;
        public bool operatorSelected = false;
        public double result = 0;

        private void SelectNumber_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            string SelectNumber = button.Content.ToString();

            if (isFirstNumber)
            {
                FirstNumber.Text += SelectNumber;
            }
            else
            {
                SecondNumber.Text += SelectNumber;
            }
        }

        private void SelectOperator_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(FirstNumber.Text))
            {
                MessageBox.Show("Строка чисел пуста", "err", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            Button button = (Button)sender;
            currentOperator = button.Content.ToString();
            operatorSelected = true;
            isFirstNumber = false;
            operator.Text = currentOperator;

        }

        private void Ravno_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(FirstNumber.Text) || string.IsNullOrEmpty(SecondNumber.Text) || string.IsNullOrEmpty(currentOperator))
            {
                MessageBox.Show("Строчки чисел или оператора пусты", "err", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            double FirstNum = Convert.ToInt32((FirstNumber.Text));
            double SecondNum = Convert.ToInt32((SecondNumber.Text));

            switch (currentOperator)
            {
                case "+":
                    result = FirstNum + SecondNum;
                    break;
                case "-":
                    result = FirstNum - SecondNum;
                    break;
                case "*":
                    result = FirstNum * SecondNum;
                    break;
                case "/":
                    if (SecondNum == 0)
                    {
                        MessageBox.Show("Делить на 0 нельзя", "err", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    else
                    {
                        result = FirstNum / SecondNum;
                        break;
                    }               
            }
            Result.Text = result.ToString();           
        }

        private void Sbros_Click(object sender, RoutedEventArgs e)
        {
            FirstNumber.Text = "";
            SecondNumber.Text = "";
            Result.Text = "";
            currentOperator = "";
            isFirstNumber = true;
            operatorSelected = false;

        }
    }
}
