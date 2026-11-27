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
            if (canvas == null) return; // Если страница ещё не загрузилась, выходим (не падаем)

            Dispatcher.Invoke(() =>
            {
                if (MainWindow.mainWindow.viewModelGames == null) return;

                if (StepCadr == 0) StepCadr = 1;
                else StepCadr = 0;

                canvas.Children.Clear();

                var pointsList = MainWindow.mainWindow.viewModelGames.SnakesPlayers.points;

                for (int iPoint = pointsList.Count - 1; iPoint >= 0; iPoint--)
                {
                    Snakes.Point SnakePoint = pointsList[iPoint];

                    // Вместо изменения SnakePoint.X, используем локальные drawX и drawY
                    int drawX = SnakePoint.X;
                    int drawY = SnakePoint.Y;

                    if (iPoint != 0)
                    {
                        Snakes.Point NextSnakePoint = pointsList[iPoint - 1];

                        if (SnakePoint.X != NextSnakePoint.X)
                        {
                            if (iPoint % 2 == 0)
                            {
                                if (StepCadr % 2 == 0) drawY -= 1;
                                else drawY += 1;
                            }
                            else
                            {
                                if (StepCadr % 2 == 0) drawY += 1;
                                else drawY -= 1;
                            }
                        }
                        else if (SnakePoint.Y != NextSnakePoint.Y)
                        {
                            if (iPoint % 2 == 0)
                            {
                                if (StepCadr % 2 == 0) drawX -= 1;
                                else drawX += 1;
                            }
                            else
                            {
                                if (StepCadr % 2 == 0) drawX += 1;
                                else drawX -= 1;
                            }
                        }
                    }

                    Brush Color = (iPoint == 0)
                        ? new SolidColorBrush(System.Windows.Media.Color.FromArgb(255, 0, 127, 14))
                        : new SolidColorBrush(System.Windows.Media.Color.FromArgb(255, 0, 198, 19));

                    Ellipse ellipse = new Ellipse()
                    {
                        Width = 20,
                        Height = 20,
                        Margin = new Thickness(drawX - 10, drawY - 10, 0, 0), // Используем drawX/drawY
                        Fill = Color,
                        Stroke = Brushes.Black
                    };

                    canvas.Children.Add(ellipse);
                }

                ImageBrush myBrush = new ImageBrush();
                myBrush.ImageSource = new BitmapImage(new Uri($"pack://application:,,,/Image/apple.jpg"));

                Ellipse points = new Ellipse()
                {
                    Width = 40,
                    Height = 40,
                    Margin = new Thickness(
                        MainWindow.mainWindow.viewModelGames.Points.X - 20,
                        MainWindow.mainWindow.viewModelGames.Points.Y - 20, 0, 0),
                    Fill = myBrush
                };

                canvas.Children.Add(points);
            });
        }
    }
}
