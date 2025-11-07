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

namespace DrewsLibrary.MiniApps
{
    /// <summary>
    /// Interaction logic for ArraySortPage.xaml
    /// </summary>
    public partial class ArraySortPage : Page
    {
        public ArraySortPage()
        {
            InitializeComponent();
        }

        private void HomeButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new HomePage());
        }

        private void SortButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string input = ArrayBox.Text.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    ArrayBox.Text = "Please enter some numbers first.";
                    return;
                }

                // Split and parse
                string[] parts = input.Split(',');
                List<int> numbers = new List<int>();

                foreach (string part in parts)
                {
                    int value;
                    if (int.TryParse(part.Trim(), out value))
                    {
                        numbers.Add(value);
                    }
                    else
                    {
                        ArrayBox.Text = $"Invalid number: '{part.Trim()}'";
                        return;
                    }
                }

                // Sort list and paste output
                numbers.Sort();
                ArrayBox.Text = string.Join(", ", numbers);
            }
            catch (Exception ex)
            {
                ArrayBox.Text = "Error: " + ex.Message;
            }
        }


    }
}
