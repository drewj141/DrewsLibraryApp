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
    /// Interaction logic for KinematicsSolver.xaml
    /// </summary>
    public partial class KinematicsSolver : Page
    {
        int u, v, a, t, s;
        public KinematicsSolver()
        {
            InitializeComponent();
        }

        private void HomeButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new HomePage());
        }

        private void SolveButton_Click(object sender, RoutedEventArgs e)
        {
            // Reset any old error message
            ErrorText.Text = "";

            // Try parsing each input
            double? u = ParseNullable(InitialVelocityBox.Text);
            double? v = ParseNullable(FinalVelocityBox.Text);
            double? a = ParseNullable(AccelerationBox.Text);
            double? t = ParseNullable(TimeBox.Text);
            double? s = ParseNullable(DisplacementBox.Text);

            try
            {
                // Apply kinematics equations based on available inputs
                // Equation set:
                // 1. v = u + a*t
                // 2. s = u*t + 0.5*a*t^2
                // 3. v^2 = u^2 + 2*a*s
                // 4. s = ((u + v)/2) * t

                //If we have any 3, we can solve for the other two

                // If we have u, a, t
                if (u.HasValue && a.HasValue && t.HasValue)
                {
                    if (!v.HasValue) v = u + a * t;
                    if (!s.HasValue) s = u * t + 0.5 * a * Math.Pow(t.Value, 2);
                }

                // If we have u, v, a
                if (u.HasValue && v.HasValue && a.HasValue)
                {
                    if (!s.HasValue) s = (Math.Pow(v.Value, 2) - Math.Pow(u.Value, 2)) / (2 * a.Value);
                    if (!t.HasValue) t = (v - u) / a;
                }

                // If we have u, v, t
                if (u.HasValue && v.HasValue && t.HasValue)
                {
                    if (!a.HasValue) a = (v - u) / t;
                    if (!s.HasValue) s = ((u + v) / 2) * t;
                }

                // If we have v, a, t
                if (v.HasValue && a.HasValue && t.HasValue)
                {
                    if (!u.HasValue) u = v - a * t;
                    if (!s.HasValue) s = v * t - 0.5 * a * Math.Pow(t.Value, 2);
                }

                // If we have s, u, t
                if (s.HasValue && u.HasValue && t.HasValue)
                {
                    if (!a.HasValue) a = (2 * (s - u * t)) / Math.Pow(t.Value, 2);
                    if (!v.HasValue) v = u + a * t;
                }

                // Update UI
                InitialVelocityBox.Text = FormatNullable(u);
                FinalVelocityBox.Text = FormatNullable(v);
                AccelerationBox.Text = FormatNullable(a);
                TimeBox.Text = FormatNullable(t);
                DisplacementBox.Text = FormatNullable(s);
            }
            catch
            {
                ErrorText.Text = "Invalid or inconsistent inputs.";
            }
        }

        private double? ParseNullable(string text)
        {
            double value;
            if (double.TryParse(text, out value))
                return value;
            else
                return null;
        }

        private string FormatNullable(double? value)
        {
            return value.HasValue ? value.Value.ToString("0.###") : "";
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            InitialVelocityBox.Clear();
            FinalVelocityBox.Clear();
            AccelerationBox.Clear();
            TimeBox.Clear();
            DisplacementBox.Clear();
        }

    }
}
