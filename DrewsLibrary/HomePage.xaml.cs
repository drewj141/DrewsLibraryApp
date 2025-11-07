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
using DrewsLibrary.MiniApps;

namespace DrewsLibrary
{
    /// <summary>
    /// Interaction logic for HomePage.xaml
    /// </summary>
    public partial class HomePage : Page
    {
        public HomePage()
        {
            InitializeComponent();
        }

        private void MazeButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new MazePage());
        }

        private void KinematicsButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new KinematicsSolver());
        }

        private void ArraySortButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ArraySortPage());
        }



    }
}
