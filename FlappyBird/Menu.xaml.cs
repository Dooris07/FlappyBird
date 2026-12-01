using System;
using System.Collections.Generic;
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

        public Menu()
        {
            InitializeComponent();
            start(0);
        }
        public Menu(int highscore)
        {
            InitializeComponent();
            start(highscore);
        }

        private void start(int? highscore)
        {
            highScore = highscore.Value == null ? 0 : highscore.Value;
            menu_tb_highscore.Text = "Highscore: " + highscore;
        }


        private void JatekAblak(object sender, RoutedEventArgs e)
        {
            Window jatek = new MainWindow(highScore);
            jatek.Show();
            this.Close();
        }
    }
}
