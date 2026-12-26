using System;
using System.Windows;

namespace WpfExample
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnCalculate_Click(object sender, RoutedEventArgs e)
        {
            double result = 0;
            string formulaName = "";

            try
            {
                if (rbFormula1.IsChecked == true)
                {
                    double a = double.Parse(txtA1.Text);
                    double b = double.Parse(txtB1.Text);
                    result = a * b;
                    formulaName = "S = a * b";
                }
                else if (rbFormula2.IsChecked == true)
                {
                    double a = double.Parse(txtA2.Text);
                    double b = double.Parse(txtB2.Text);
                    result = 2 * (a + b);
                    formulaName = "P = 2*(a+b)";
                }
                else if (rbFormula3.IsChecked == true)
                {
                    double a = double.Parse(txtA3.Text);
                    result = Math.Pow(a, 3);
                    formulaName = "V = a^3";
                }
                else if (rbFormula4.IsChecked == true)
                {
                    double a = double.Parse(txtA4.Text);
                    double b = double.Parse(txtB4.Text);
                    result = Math.Sqrt(Math.Pow(a, 2) + Math.Pow(b, 2));
                    formulaName = "С = sqrt(a^2+b^2)";
                }
                else
                {
                    MessageBox.Show("Выберите формулу для расчета!");
                    return;
                }

                // Вывод результата в заголовок окна согласно заданию
                this.Title = $"{formulaName} = {result:F2}";
            }
            catch (FormatException)
            {
                MessageBox.Show("Ошибка: введите корректные числовые значения!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}");
            }
        }

        private void txtA3_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {

        }
    }
}