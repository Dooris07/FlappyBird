using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace FlappyBird
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private DispatcherTimer timer;

        double gravity;
        int jumpHeight = 10;


        Random r = new Random();


        int actualScore = 0;
        int highScoremain;

        string[] trunks = ["trunk1", "trunk2", "trunk3", "trunk4", "trunk5"];
        int trunkVisible = 800;
        int kimentSzamlalo = 0;
        Image firstTrunk;

        private List<Rectangle> raindrops = new List<Rectangle>();
        bool isRaining = false;

        public MainWindow(int? highscore)
        {
            InitializeComponent();
            GameCanvas.Focus();
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(20);
            highScoremain = highscore.Value == null ? 0 : highscore.Value;
            Start();
            timer.Tick += Haladas;
            //if (highscore.Value == null)
            //{
            //    highScoremain = 0;
            //}
            //else
            //{
            //    highScoremain= highscore.Value;
            //}
        }

        private void Haladas(object? sender, EventArgs e)
        {
            double bribPos = Canvas.GetTop(birb);
            Canvas.SetTop(birb, bribPos + gravity);
            EdgeHitting();
            TrunkMove();
            HitboxCheck();
            if (gravity < jumpHeight)
            {
                gravity++;
                BirdRotation(gravity);
            }
            HatterValaszto();
            if (isRaining == true)
            {
                RainFall();
            }
        }

        private void BirdRotation(double gravity)
        {

            RotateTransform rotation = new RotateTransform(gravity);
            birb.RenderTransform = rotation;
        }

        private void HitboxCheck()
        {
            Rect birbHitbox = new Rect(Canvas.GetLeft(birb) + 5, Canvas.GetTop(birb) + 10, birb.ActualWidth, birb.ActualHeight - 10);

            foreach (Image item in GameCanvas.Children.OfType<Image>())
            {
                if (trunks.Contains(item.Tag))
                {
                    Rect trunkHitbox = new Rect(Canvas.GetLeft(item) + 50, Canvas.GetTop(item), item.ActualWidth - 70, item.ActualHeight);
                    if (trunkHitbox.IntersectsWith(birbHitbox))
                    {
                        Restart();

                        timer.Stop();
                    }

                }
            }
        }

        private void jump(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space)
            {
                gravity = -jumpHeight;
            }
        }

        private void EdgeHitting()
        {
            double bribPos = Canvas.GetTop(birb);
            if (bribPos < 0 || bribPos > 400)
            {
                timer.Stop();
                Restart();

            }
        }

        private void TrunkMove()
        {
            kimentSzamlalo = 0;
            foreach (Image item in GameCanvas.Children.OfType<Image>())
            {
                if (trunks.Contains(item.Tag))
                {
                    double posLeft = Canvas.GetLeft(item);
                    if (posLeft < -155)
                    {
                        Canvas.SetLeft(item, 1600);
                        if (kimentSzamlalo == 1)
                        {
                            double botPosTop = Canvas.GetTop(item);
                            double topPosTop = Canvas.GetTop(firstTrunk);
                            int felLeMozgas;
                            do
                            {
                                felLeMozgas = r.Next(-50, 50);
                            }
                            while (topPosTop + felLeMozgas < 20 - item.Height || botPosTop + felLeMozgas > 420);
                            Canvas.SetTop(item, botPosTop + felLeMozgas);
                            Canvas.SetTop(firstTrunk, topPosTop + felLeMozgas);
                            kimentSzamlalo = 0;
                            ScoreUp();
                        }
                        else
                        {
                            firstTrunk = item;
                            kimentSzamlalo++;
                        }

                    }
                    else
                    {
                        Canvas.SetLeft(item, posLeft - 5);
                    }

                    if (posLeft <= trunkVisible)
                    {
                        item.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        item.Visibility = Visibility.Hidden;
                    }
                }
            }
        }

        private void HatterValaszto()
        {
            if (actualScore == 1)
            {
                FogBg();
            }
            else if (actualScore >= 2)
            {
                Rain();
                trunkVisible = 800;
            }
            else
            {
                jumpHeight = 10;
                trunkVisible = 800;
            }
        }

        private void FogBg()
        {
            bg.Source = new BitmapImage(new Uri("/Images/fogforest.png", UriKind.Relative));
            bg.Height = 550;
            trunkVisible = 400;
            //foreach (Image item in GameCanvas.Children.OfType<Image>())
            //{
            //    if (trunks.Contains(item.Tag) && Canvas.GetLeft(item) > 800)
            //    {
            //        item.Source = new BitmapImage(new Uri("/Images/birchtrans.png", UriKind.Relative));
            //    }
            //}
        }


        private void Rain()
        {
            bg.Source = new BitmapImage(new Uri("/Images/rainyforest.jpg", UriKind.Relative));
            bg.Height = 550;
            jumpHeight = 7;

            for (int i = 0; i < 50; i++)
            {
                Rectangle drop = new Rectangle();
                drop.Width = 2;
                drop.Height = 10;
                drop.Fill = Brushes.Black;
                Canvas.SetLeft(drop, r.Next(0, 800));
                Canvas.SetTop(drop, r.Next(40, 80));
                raindrops.Add(drop);
                Panel.SetZIndex(drop, 10);
                
            }
            RainFall();
            isRaining = true;
        }

        private void RainFall()
        {

            foreach (var drop in raindrops)
            {
                double po = Canvas.GetTop(drop);
                Canvas.SetTop(drop, po - 10);
            }
            //double pos = Canvas.GetLeft();
            //int mozgatas;
            //do
            //{
            //    mozgatas = r.Next(-50, 50);
            //}
            //while (pos + mozgatas < 0 || pos + mozgatas > 800);
        }

        private void ScoreUp()
        {
            actualScore++;
            score.Text = "Score: " + actualScore;
            score.Refresh();

        }



        private void Start()
        {

            foreach (var item in GameCanvas.Children.OfType<Image>())
            {
                Image trunk = item as Image;
                switch ((trunk).Tag)
                {
                    case "trunk1":
                        Canvas.SetLeft(trunk, 800);
                        break;
                    case "trunk2":
                        Canvas.SetLeft(trunk, 1150);
                        break;
                    case "trunk3":
                        Canvas.SetLeft(trunk, 1500);
                        break;
                    case "trunk4":
                        Canvas.SetLeft(trunk, 1850);
                        break;
                    case "trunk5":
                        Canvas.SetLeft(trunk, 2200);
                        break;
                }

            }
            foreach (Image item in GameCanvas.Children.OfType<Image>())
            {
                if (trunks.Contains(item.Tag))
                {
                    double posLeft = Canvas.GetLeft(item);

                    if (kimentSzamlalo == 1)
                    {
                        double botPosTop = Canvas.GetTop(item);
                        double topPosTop = Canvas.GetTop(firstTrunk);
                        int felLeMozgas;
                        do
                        {
                            felLeMozgas = r.Next(-80, 80);
                        }
                        while (topPosTop + felLeMozgas < 20 - item.Height || botPosTop + felLeMozgas > 420);
                        Canvas.SetTop(item, botPosTop + felLeMozgas);
                        Canvas.SetTop(firstTrunk, topPosTop + felLeMozgas);
                        kimentSzamlalo = 0;
                    }
                    else
                    {
                        firstTrunk = item;
                        kimentSzamlalo++;
                    }


                }
            }
            tb_highScore.Text = "HighScore: " + highScoremain;
            tb_highScore.Refresh();
            Canvas.SetTop(birb, 214);
            timer.Start();
        }

        private void Restart()
        {
            MessageBox.Show("Game over!");
            if (actualScore > highScoremain)
            {
                highScoremain = actualScore;
            }
            Window menu = new Menu(highScoremain);
            menu.Show();
            this.Close();
        }
    }

    public static class ExtensionMethods
    {
        private static readonly Action EmptyDelegate = delegate { };

        public static void Refresh(this System.Windows.UIElement uiElement)
        {
            // Lefuttatja az összes függőben lévő renderelési prioritású UI műveletet
            uiElement.Dispatcher.Invoke(DispatcherPriority.Render, EmptyDelegate);
        }
    }
}