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
                
        public void Otvet_Click(object sender, RoutedEventArgs e)
        {
            double correctAnswers = 0;
            double totalQuestions = 15;

            RadioButton[] correctRadioButtons =
            {CorrectAnswer1, CorrectAnswer2, CorrectAnswer3,
            CorrectAnswer4, CorrectAnswer5, CorrectAnswer6,
            CorrectAnswer7, CorrectAnswer8, CorrectAnswer9,
            CorrectAnswer10, CorrectAnswer11, CorrectAnswer12,
            CorrectAnswer13, CorrectAnswer14, CorrectAnswer15
            };

            foreach (RadioButton radiobutton in correctRadioButtons)
            {
                if (radiobutton != null && radiobutton.IsChecked == true)
                {
                    correctAnswers++;
                }
            }           
            MessageBox.Show($"Правильных ответов: {correctAnswers} из {totalQuestions}" + $" Результат: {(correctAnswers / totalQuestions * 100):F1}%");
        }
    }
}
