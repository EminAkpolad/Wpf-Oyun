using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace AlevOyunu
{
    public partial class MainWindow : Window
    {
        Random rand = new Random();
        bool sol, sag;
        double oyuncuHizi = 10;
        double topHizi = 2;
        int puan = 0;
        int Zamanlayici = 0;

        public MainWindow()
        {
            InitializeComponent();
            CompositionTarget.Rendering += AnaDongu;
            MyCanvas.Focus(); 
        }

        private void AnaDongu(object sender, EventArgs e)
        {
            OyuncuHareket();
            AlevTopu();
            Guncelle();

            ScoreLabel.Content = "Puan: " + puan;
        }

        private void OyuncuHareket()
        {
            if (sol && Canvas.GetLeft(Player) > 0)
            {
                Canvas.SetLeft(Player, Canvas.GetLeft(Player) - oyuncuHizi);
            }
            if (sag && Canvas.GetLeft(Player) + Player.Width < MyCanvas.ActualWidth)
            {
                Canvas.SetLeft(Player, Canvas.GetLeft(Player) + oyuncuHizi);
            }
        }

        private void AlevTopu()
        {
            Zamanlayici++;
            if (Zamanlayici > 70)
            {
                Rectangle yeniAlev = new Rectangle { Tag = "AlevTopu",RadiusX=80,RadiusY=20, Width = 40, Height = 40, Fill = Brushes.Red };

                double genislik = MyCanvas.ActualWidth > 0 ? MyCanvas.ActualWidth - 30 : 370;

                Canvas.SetLeft(yeniAlev, rand.Next(0, (int)genislik));
                Canvas.SetTop(yeniAlev, -40);
                MyCanvas.Children.Add(yeniAlev);
                Zamanlayici = 0;
            }
        }

        private void Guncelle()
        {
            foreach (var x in MyCanvas.Children.OfType<Rectangle>().ToList())
            {
                if ((string)x.Tag == "AlevTopu")
                {
                    Canvas.SetTop(x, Canvas.GetTop(x) + topHizi);

                    Rect OyuncuAlani = new Rect(Canvas.GetLeft(Player), Canvas.GetTop(Player), Player.Width, Player.Height);
                    Rect AlevAlani = new Rect(Canvas.GetLeft(x), Canvas.GetTop(x), x.Width, x.Height);

                    if (OyuncuAlani.IntersectsWith(AlevAlani))
                    {
                        OyunBitti();
                        return;
                    }

                    if (Canvas.GetTop(x) > MyCanvas.ActualHeight)
                    {
                        MyCanvas.Children.Remove(x);
                        puan++;
                    }
                    if(Canvas.GetTop(x) > MyCanvas.ActualHeight)
                    {
                        MyCanvas.Children.Remove(x);
                        topHizi = 2 + (puan * 0.05);
                    }
                }
            }
        }

        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Left) sol = true;
            if (e.Key == Key.Right) sag = true;
        }

        private void OnKeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Left) sol = false;
            if (e.Key == Key.Right) sag = false;
        }

        private void OyunBitti()
        {
            CompositionTarget.Rendering -= AnaDongu;
            MessageBox.Show("Yandın!!! Skorun: " + puan);
            Application.Current.Shutdown();
        }
    }
}