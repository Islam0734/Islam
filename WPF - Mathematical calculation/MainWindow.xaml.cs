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

namespace WPF___Mathematical_calculation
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


        private void btnResult_Click(object sender, RoutedEventArgs e)
        {
            if(double.TryParse(txtA.Text, out double A) &&
               double.TryParse(txtB.Text, out double B) &&
               double.TryParse(txtC.Text, out double C))
            {
                double sum = A + B + C;
                double raznost = A - B - C;
                double ymnoj = A * B * C;


                string text = C != 0 ? (A / C).ToString("F2") : "Ошибка (деления на 0)";
            if (ymnoj > 150)
                {
                    sum *= 10;
                }
                else
                {
                    raznost /= 2;
                }
                txtResult.Text = $"Сумма: {sum} \n" +
                        $"Разность: {raznost} \n" +
                        $"Произведение: {ymnoj} \n" +
                        $"Частное: {text} \n";
            }
            else
            {
                MessageBox.Show("Введите правильные числа");
            }


        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            txtA.Clear();
            txtB.Clear();
            txtC.Clear();
            txtResult.Clear();
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
