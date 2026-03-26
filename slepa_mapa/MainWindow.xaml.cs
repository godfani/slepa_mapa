using blind_map;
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

namespace mapa
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<MapPoint> points = new List<MapPoint>()
        {
            new MapPoint { Name = "Praha", XPercent = 0.4200, YPercent = 0.4125 },
            new MapPoint { Name = "Brno", XPercent = 0.7420, YPercent = 0.7150 },
            new MapPoint { Name = "Ostrava", XPercent = 0.9720, YPercent = 0.5210 }
        };

        MapPoint activeCity;
        Random rnd = new Random();
        int score = 0;
        int currentRound = 0;

        public MainWindow()
        {
            InitializeComponent();
            Loaded += (s, e) => { DrawPoints(); AskNextCity(); };
        }

        void AskNextCity()
        {
            if (currentRound >= points.Count)
            {
                MessageBox.Show($"Konec! Skóre: {score} z {points.Count}");
                score = 0; currentRound = 0;
            }

            activeCity = points[rnd.Next(points.Count)];
            MessageBox.Show($"Najdi město: {activeCity.Name}");
        }

        void DrawPoints()
        {
            OverlayCanvas.Children.Clear();
            foreach (var p in points)
            {
                Button btn = new Button { Content = "✘", Tag = p };
                btn.Click += (s, e) => {
                    currentRound++;
                    if (((MapPoint)((Button)s).Tag).Name == activeCity.Name)
                    {
                        score++;
                        MessageBox.Show("Správně!");
                    }
                    else
                    {
                        MessageBox.Show("Špatně!");
                    }
                    AskNextCity();
                };

                OverlayCanvas.Children.Add(btn);
                btn.UpdateLayout();
                Canvas.SetLeft(btn, (MapImage.ActualWidth * p.XPercent) - (btn.ActualWidth / 2));
                Canvas.SetTop(btn, (MapImage.ActualHeight * p.YPercent) - (btn.ActualHeight / 2));
            }
        }

        private void MapImage_SizeChanged(object sender, SizeChangedEventArgs e) => DrawPoints();

        private void MapImage_MouseDown(object sender, MouseButtonEventArgs e)
        {
            var p = e.GetPosition(MapImage);
            MessageBox.Show($"X={p.X / MapImage.ActualWidth:F4}, Y={p.Y / MapImage.ActualHeight:F4}");
        }
    }
}