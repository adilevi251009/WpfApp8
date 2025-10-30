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

namespace WpfApp8
{
        public partial class MainWindow : Window
        {
            public MainWindow()
            {
                InitializeComponent();
            }
            public void CreateBorder(string text)
            {
                Border bt = new Border();
                bt.Background = new SolidColorBrush(Color.FromRgb(255, 182, 193));
                bt.Margin = new Thickness(5);
                bt.CornerRadius = new CornerRadius(8);
                bt.BorderBrush = Brushes.White;
                bt.BorderThickness = new Thickness(2);
                bt.Padding = new Thickness(5);

                TextBlock tb2 = new TextBlock();
                tb2.Text = text;
                tb2.Foreground = Brushes.White;
                tb2.FontSize = 18;
                tb2.FontWeight = FontWeights.Bold;
                tb2.HorizontalAlignment = HorizontalAlignment.Center;
            
            bt.Child = tb2;
            history.Children.Insert(0, bt);
            }

            private double GetNumber(TextBox tb)
            {
                double.TryParse(tb.Text, out double num);
                return num;
            }

            private void Sum_Click(object sender, RoutedEventArgs e)
            {
                double n1 = GetNumber(txtNum1);
                double n2 = GetNumber(txtNum2);
                double res = n1 + n2;
                txtResult.Text = res.ToString();
                CreateBorder($"{n1} + {n2} = {res}");
            }

            private void Sub_Click(object sender, RoutedEventArgs e)
            {
                double n1 = GetNumber(txtNum1);
                double n2 = GetNumber(txtNum2);
                double res = n1 - n2;
                txtResult.Text = res.ToString();
                CreateBorder($"{n1} - {n2} = {res}");
            }

            private void Mul_Click(object sender, RoutedEventArgs e)
            {
                double n1 = GetNumber(txtNum1);
                double n2 = GetNumber(txtNum2);
                double res = n1 * n2;
                txtResult.Text = res.ToString();
                CreateBorder($"{n1} * {n2} = {res}");
            }

            private void Div_Click(object sender, RoutedEventArgs e)
            {
                double n1 = GetNumber(txtNum1);
                double n2 = GetNumber(txtNum2);

                if (n2 == 0)
                {
                    MessageBox.Show("לא ניתן לחלק באפס", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    txtResult.Text = "Error";
                    CreateBorder($"{n1} / {n2} = Error");
                    return;
                }

                double res = n1 / n2;
                txtResult.Text = res.ToString();
                CreateBorder($"{n1} / {n2} = {res}");
            }
        }
    }


