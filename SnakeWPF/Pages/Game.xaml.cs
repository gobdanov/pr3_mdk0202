using Common.Classes;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace SnakeWPF.Pages
{
    /// <summary>
    /// Interaction logic for Game.xaml
    /// </summary>
    public partial class Game : Page
    {
        public Game()
        {
            InitializeComponent();

        }
        public int StepCadr = 0;
        public void CreateUI()
        {
            if (canvas == null) return;

            Dispatcher.Invoke(() =>
            {
                var games = MainWindow.mainWindow.allGames;
                if (games == null) return;

                if (StepCadr == 0) StepCadr = 1;
                else StepCadr = 0;

                canvas.Children.Clear();

                System.Windows.Media.Color[] colors = new System.Windows.Media.Color[]
                {
            System.Windows.Media.Color.FromArgb(255, 0, 127, 14),
            System.Windows.Media.Color.FromArgb(255, 0, 100, 255), 
            System.Windows.Media.Color.FromArgb(255, 255, 50, 50) 
                };

                int snakeIndex = 0;

                foreach (var game in games)
                {
                    var pointsList = game.SnakesPlayers.points;
                    var baseColor = colors[snakeIndex % colors.Length];
                    snakeIndex++;

                    for (int iPoint = pointsList.Count - 1; iPoint >= 0; iPoint--)
                    {
                        Snakes.Point SnakePoint = pointsList[iPoint];
                        int drawX = SnakePoint.X;
                        int drawY = SnakePoint.Y;

                        if (iPoint != 0)
                        {
                            Snakes.Point NextSnakePoint = pointsList[iPoint - 1];

                            if (SnakePoint.X != NextSnakePoint.X)
                            {
                                if (iPoint % 2 == 0) drawY += (StepCadr % 2 == 0) ? -1 : 1;
                                else drawY += (StepCadr % 2 == 0) ? 1 : -1;
                            }
                            else if (SnakePoint.Y != NextSnakePoint.Y)
                            {
                                if (iPoint % 2 == 0) drawX += (StepCadr % 2 == 0) ? -1 : 1;
                                else drawX += (StepCadr % 2 == 0) ? 1 : -1;
                            }
                        }

                        Brush brush = (iPoint == 0)
                            ? new SolidColorBrush(baseColor)
                            : new SolidColorBrush(System.Windows.Media.Color.FromArgb(
                                baseColor.A,
                                (byte)Math.Min(255, baseColor.R + 50),
                                (byte)Math.Min(255, baseColor.G + 50),
                                (byte)Math.Min(255, baseColor.B + 50)));

                        Ellipse ellipse = new Ellipse()
                        {
                            Width = 20,
                            Height = 20,
                            Margin = new Thickness(drawX - 10, drawY - 10, 0, 0),
                            Fill = brush,
                            Stroke = Brushes.Black
                        };

                        canvas.Children.Add(ellipse);
                    }
                    ImageBrush myBrush = new ImageBrush();
                    myBrush.ImageSource = new BitmapImage(new Uri($"pack://application:,,,/Image/apple.jpg"));

                    Ellipse apple = new Ellipse()
                    {
                        Width = 40,
                        Height = 40,
                        Margin = new Thickness(game.Points.X - 20, game.Points.Y - 20, 0, 0),
                        Fill = myBrush
                    };

                    canvas.Children.Add(apple);
                }
            });
        }
    }
}
