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
using System.Windows.Shapes;

namespace WpfApp1
{
    /// <summary>
    /// Логика взаимодействия для SetName.xaml
    /// </summary>
    public partial class SetName : Window
    {
        public SetName()
        {
            InitializeComponent();
        }


        private void GoToTest_Click(object sender, RoutedEventArgs e)
        {
            string name = GetName.Text;                      
            MainWindow mainWindow = new MainWindow(name);
            this.Close();
            mainWindow.Show();

        }
    }
}
