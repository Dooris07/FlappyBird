using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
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
        int jumpHeight = 8;


        Random r = new Random();


        int actualScore = 0;
        int highScoremain;

        List<Image> oakTrunks = new List<Image>();
        string[] trunks = ["trunk1", "trunk2", "trunk3", "trunk4", "trunk5"];
        int trunkVisible = 800;
        int kimentSzamlalo = 0;
        Image firstTrunk;
        int gamba = 0;

        private List<Image> raindrops = new List<Image>();
        bool isRaining = false;

        Image birb;


        public MainWindow(int? highscore, Image birbMenu)
        {
            InitializeComponent();
            GameCanvas.Focus();
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(20);
            highScoremain = highscore.Value == null ? 0 : highscore.Value;
            birb = birbMenu;

            TrunkTransfer();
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
            if (birb.Source.ToString() != "pack://application:,,,/Images/Birds/colibritrans.png")
            {
                if (gravity < jumpHeight)
                {
                    gravity++;
                    BirdRotation(gravity);
                }
            }
            else
            {
                gravity = 0;
                BirdRotation(gravity);
            }

            if (isRaining == true)
            {
                RainFall();
            }
        }

        private void TrunkTransfer()
        {
            foreach (Image item in GameCanvas.Children.OfType<Image>())
            {
                if (trunks.Contains(item.Tag))
                {
                    oakTrunks.Add(item);
                }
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

            foreach (Image item in oakTrunks)
            {


                Rect trunkHitbox = new Rect(Canvas.GetLeft(item) + 50, Canvas.GetTop(item), item.ActualWidth - 70, item.ActualHeight);
                if (trunkHitbox.IntersectsWith(birbHitbox))
                {
                    Restart();
                    timer.Stop();
                }
            }
        }

        private void jump(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space)
            {
                gravity = -jumpHeight;
            }

            if (birb.Source.ToString() == "pack://application:,,,/Images/Birds/colibritrans.png")
            {
                if (e.Key == Key.Up)
                {
                    gravity = -7;
                }
                else if (e.Key == Key.Down)
                {
                    gravity = 7;
                }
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
            foreach (Image item in oakTrunks)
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

        private void HatterValaszto()
        {
            if (actualScore % 2 == 0)
            {
                gamba = r.Next(1, 4);
            }

            if (gamba == 1)
            {
                FogBg();
                StopRain();
                jumpHeight = 10;
                LoadTree("/Images/Trunks/birchtrans.png");
            }
            else if (gamba == 2)
            {

                Rain();
                trunkVisible = 800;
                fog.Visibility = Visibility.Hidden;
                LoadTree("/Images/Trunks/savannahtrans.png");
            }
            else
            {
                bg.Source = new BitmapImage(new Uri("/Images/forest.png", UriKind.Relative));

                StopRain();
                jumpHeight = 10;
                trunkVisible = 800;
                fog.Visibility = Visibility.Hidden;
                LoadTree("/Images/Trunks/trunktrans.png");
            }
        }

        private void LoadTree(string url)
        {

            foreach (Image item in oakTrunks)
            {
                item.Source = new BitmapImage(new Uri(url, UriKind.Relative));
            }
        }

        private void FogBg()
        {
            bg.Source = new BitmapImage(new Uri("/Images/fogforest.png", UriKind.Relative));
            bg.Height = 550;
            trunkVisible = 600;
            fog.Visibility = Visibility.Visible;
        }


        private void Rain()
        {
            bg.Source = new BitmapImage(new Uri("/Images/rainyforest.jpg", UriKind.Relative));
            bg.Height = 550;
            jumpHeight = 7;

            for (int i = 0; i < 70; i++)
            {
                Image drop = new Image();
                drop.Source = new BitmapImage(new Uri("/Images/rainDroptrans.png", UriKind.Relative));
                drop.Width = 7;
                drop.Height = 14;
                Canvas.SetLeft(drop, r.Next(0, 800));
                Canvas.SetTop(drop, r.Next(-700, -10));
                raindrops.Add(drop);
                Panel.SetZIndex(drop, 10);
                drop.Visibility = Visibility.Visible;
                GameCanvas.Children.Add(drop);

            }
            isRaining = true;
        }

        private void RainFall()
        {

            foreach (var drop in raindrops)
            {
                double poTop = Canvas.GetTop(drop);
                double poLeft = Canvas.GetLeft(drop);

                Canvas.SetTop(drop, poTop + 10);

                if (poTop >= 500)
                {
                    Canvas.SetTop(drop, -10);
                    int mozgatas;
                    do
                    {
                        mozgatas = r.Next(-50, 50);
                    }
                    while (poLeft + mozgatas < 0 || poLeft + mozgatas > 800);
                    Canvas.SetLeft(drop, poLeft + mozgatas);
                }
            }
        }

        private void StopRain()
        {
            isRaining = false;
            foreach (var item in raindrops)
            {
                GameCanvas.Children.Remove(item);
            }
            raindrops.Clear();
        }

        private void ScoreUp()
        {
            actualScore++;
            score.Text = "Score: " + actualScore;
            score.Refresh();
            HatterValaszto();

        }



        private void Start()
        {

            Canvas.SetLeft(birb, 69);
            Canvas.SetTop(birb, 214);
            Panel.SetZIndex(birb, 2);
            birb.Width = 90;
            birb.Height = 50;
            if (birb.Parent is Panel parentPanel)
            {
                parentPanel.Children.Remove(birb);
            }
            GameCanvas.Children.Add(birb);

            foreach (var item in oakTrunks)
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
            foreach (Image item in oakTrunks)
            {

                double posLeft = Canvas.GetLeft(item);

                if (kimentSzamlalo == 1)
                {
                    double botPosTop = Canvas.GetTop(item);
                    double topPosTop = Canvas.GetTop(firstTrunk);
                    int felLeMozgas;
                    do
                    {
                        felLeMozgas = r.Next(-120, 120);
                    }
                    while ((felLeMozgas > 20 || felLeMozgas < -20) && (topPosTop + felLeMozgas < 20 - item.Height || botPosTop + felLeMozgas > 420));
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