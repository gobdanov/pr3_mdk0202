using System.Windows;
using System.Windows.Controls;

namespace SnakeWPF.Pages
{
    /// <summary>
    /// Interaction logic for EndGame.xaml
    /// </summary>
    public partial class EndGame : Page
    {
        public EndGame()
        {
            InitializeComponent();

            // Ищем свою змейку по имени
            var myGame = MainWindow.mainWindow.allGames?.Find(x => x.Name == MainWindow.mainWindow.ViewModelUserSettings.Name);

            name.Content = MainWindow.mainWindow.ViewModelUserSettings.Name;
            top.Content = myGame?.Top ?? 0;
            glasses.Content = myGame?.SnakesPlayers?.points != null
                ? $"{myGame.SnakesPlayers.points.Count - 3} glasses"
                : "0 glasses";

            MainWindow.mainWindow.receivingUdpClient?.Close();
        }

        private void OpenHome(object sender, RoutedEventArgs e)
        {
            MainWindow.mainWindow.Game = new Pages.Game();
            MainWindow.mainWindow.OpenPage(MainWindow.mainWindow.Home);
        }
    }
}
