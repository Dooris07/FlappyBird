using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace FlappyBird
{
    /// <summary>
    /// Interaction logic for Menu.xaml
    /// </summary>
    public partial class Menu : Window
    {
        int highScore=0;
        Image display = new Image();

        public Menu()
        {
            InitializeComponent();
            start(0);
            display.Height = 197;
            display.Width = 243;
            MenuGrid.Children.Add(display);
        }
        public Menu(int highscore)
        {
            InitializeComponent();
            start(highscore);
            display.Height = 197;
            display.Width = 243;
            MenuGrid.Children.Add(display);
        }

        private void start(int? highscore)
        {
            highScore = highscore.Value == null ? 0 : highscore.Value;
            menu_tb_highscore.Text = "Highscore: " + highscore;
        }


        private void JatekAblak(object sender, RoutedEventArgs e)
        {
            if (lb.SelectedItem == null)
            {
                MessageBox.Show("You must choose a bird!");
                
            }
            else
            {
                Image birbMenu = display;
                Window jatek = new MainWindow(highScore, birbMenu);
                MenuGrid.Children.Remove(display);
                jatek.Show();
                this.Close();
            }
        }

        private void Display(object sender, SelectionChangedEventArgs e)
        {
            if (lb.SelectedItem == canari)
            {
                display.Source = new BitmapImage(new Uri("/Images/Birds/canaritrans.png", UriKind.Relative));
            }
            else if (lb.SelectedItem == cardinal)
            {
                display.Source = new BitmapImage(new Uri("/Images/Birds/cardinaltrans.png", UriKind.Relative));
            }
            else if (lb.SelectedItem == cockatoo)
            {
                display.Source = new BitmapImage(new Uri("/Images/Birds/cockatootrans.png", UriKind.Relative));
            }
            else if (lb.SelectedItem == colibri)
            {
                display.Source = new BitmapImage(new Uri("/Images/Birds/colibritrans.png", UriKind.Relative));
            }
            else if (lb.SelectedItem == toucan)
            {
                display.Source = new BitmapImage(new Uri("/Images/Birds/toucantrans.png", UriKind.Relative));
            }
        }

    }
}
