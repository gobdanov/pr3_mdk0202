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

            var vmg = MainWindow.mainWindow.viewModelGames;

            name.Content = MainWindow.mainWindow.ViewModelUserSettings.Name;
            top.Content = vmg?.Top ?? 0;
            glasses.Content = vmg?.SnakesPlayers?.points != null
                ? $"{vmg.SnakesPlayers.points.Count - 3} glasses"
                : "0 glasses";

            MainWindow.mainWindow.receivingUdpClient?.Close();
            MainWindow.mainWindow.viewModelGames = null;
        }

        private void OpenHome(object sender, RoutedEventArgs e)
        {
            MainWindow.mainWindow.Game = new Pages.Game();
            MainWindow.mainWindow.OpenPage(MainWindow.mainWindow.Home);
        }
    }
}
