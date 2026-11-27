using System;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using Newtonsoft.Json;

namespace SnakeWPF.Pages
{
    /// <summary>
    /// Interaction logic for Home.xaml
    /// </summary>
    public partial class Home : Page
    {
        public Home()
        {
            InitializeComponent();
        }
        private void StartGame(object sender, RoutedEventArgs e)
        {
            // В Home.StartGame:
            MainWindow.remotePort = 5001; // Сервер всегда на 5001
            MainWindow.mainWindow.ViewModelUserSettings.Port = port.Text; // Порт клиента (5000 или 5002)
            if (MainWindow.mainWindow.receivingUdpClient != null)
                MainWindow.mainWindow.receivingUdpClient.Close();

            IPAddress UserIPAddress;
            if (!IPAddress.TryParse(ip.Text, out UserIPAddress))
            {
                MessageBox.Show("Please use the IP address in the format X.X.X.X.");
                return;
            }

            int UserPort;
            if (!int.TryParse(port.Text, out UserPort))
            {
                MessageBox.Show("Please use the port as a number.");
                return;
            }

            // Клиент слушает на СВОЕМ порту (UserPort)
            MainWindow.mainWindow.ViewModelUserSettings.IPAddress = ip.Text;
            MainWindow.mainWindow.ViewModelUserSettings.Port = port.Text;
            MainWindow.mainWindow.ViewModelUserSettings.Name = name.Text;

            // Сервер находится на 127.0.0.1:5001 (ЗАХАРДКОДЬ или добавь поле)
            MainWindow.remoteIPAddress = UserIPAddress;
            MainWindow.remotePort = 5001; // <-- ВАЖНО: отправляем на сервер (5001), а не на свой порт!

            MainWindow.mainWindow.viewModelGames = null;

            MainWindow.mainWindow.StartReceiver();

            MainWindow.Send("/start|" + JsonConvert.SerializeObject(MainWindow.mainWindow.ViewModelUserSettings));
        }
    }
}
