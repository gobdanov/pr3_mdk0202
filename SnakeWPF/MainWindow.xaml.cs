using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Common.Classes;
using Newtonsoft.Json;

namespace SnakeWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            mainWindow = this;
            OpenPage(Home);
        }

        public static MainWindow mainWindow;

        public ViewModelUserSettings ViewModelUserSettings = new ViewModelUserSettings();

        public ViewModelGames viewModelGames = null;
        public List<ViewModelGames> allGames = null;

        public static IPAddress remoteIPAddress = IPAddress.Parse("127.0.0.1");

        public static int remotePort = 5001;

        public Thread tRec;

        public UdpClient receivingUdpClient;

        public Pages.Home Home = new Pages.Home();

        public Pages.Game Game = new Pages.Game();
        public void OpenPage(Page PageOpen)
        {
            DoubleAnimation startAnimation = new DoubleAnimation();
            startAnimation.From = 1;
            startAnimation.To = 0;
            startAnimation.Duration = TimeSpan.FromSeconds(0.6);

            startAnimation.Completed += delegate
            {
                frame.Navigate(PageOpen);

                DoubleAnimation endAnimation = new DoubleAnimation();
                endAnimation.From = 0;
                endAnimation.To = 1;
                endAnimation.Duration = TimeSpan.FromSeconds(0.6);

                frame.BeginAnimation(OpacityProperty, endAnimation);
            };

            frame.BeginAnimation(OpacityProperty, startAnimation);
        }
        public void StartReceiver()
        {
            tRec = new Thread(new ThreadStart(Receiver));
            tRec.IsBackground = true; 
            tRec.Start();
        }

        public void Receiver()
        {
            int port;
            if (!int.TryParse(ViewModelUserSettings.Port, out port)) return;

            receivingUdpClient = new UdpClient(port);
            IPEndPoint RemoteIpEndPoint = null;
            bool gameOpened = false;

            while (true)
            {
                try
                {
                    byte[] receiveBytes = receivingUdpClient.Receive(ref RemoteIpEndPoint);
                    string returnData = Encoding.UTF8.GetString(receiveBytes);

                    if (string.IsNullOrWhiteSpace(returnData) || !returnData.TrimStart().StartsWith("["))
                    {
                        Debug.WriteLine("Игнорируем не-JSON пакет: " + returnData);
                        continue;
                    }

                    List<ViewModelGames> parsedList = null;
                    try
                    {
                        parsedList = JsonConvert.DeserializeObject<List<ViewModelGames>>(returnData);
                    }
                    catch (JsonException jsonEx)
                    {
                        Debug.WriteLine("Ошибка парсинга JSON: " + jsonEx.Message + "\nПакет: " + returnData);
                        continue;
                    }

                    if (parsedList == null) continue;

                    if (!gameOpened)
                    {
                        Dispatcher.Invoke(() => OpenPage(Game));
                        gameOpened = true;
                    }

                    allGames = parsedList;

                    var myGame = allGames.Find(x => x.Name == ViewModelUserSettings.Name);

                    if (myGame != null && myGame.SnakesPlayers.GameOver)
                    {
                        viewModelGames = myGame; 
                        Dispatcher.Invoke(() => OpenPage(new Pages.EndGame()));
                        break;
                    }
                    else
                    {
                        Dispatcher.Invoke(() => Game.CreateUI());
                    }
                }
                catch (ObjectDisposedException) { break; }
                catch (Exception ex) { Debug.WriteLine("Ошибка в Receiver: " + ex.Message); }
            }
        }
        public static void Send(string datagram)
        {

            UdpClient sender = new UdpClient();
            IPEndPoint endPoint = new IPEndPoint(remoteIPAddress, remotePort);

            try
            {
                byte[] bytes = Encoding.UTF8.GetBytes(datagram);

                sender.Send(bytes, bytes.Length, endPoint);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Возникло исключение: " + ex.ToString() + "\n " + ex.Message);
            }
            finally
            {
                sender.Close();
            }
        }
        private void EventKeyUp(object sender, KeyEventArgs e)
        {

            if (!string.IsNullOrEmpty(ViewModelUserSettings.IPAddress) &&
                !string.IsNullOrEmpty(ViewModelUserSettings.Port) &&
                MainWindow.mainWindow.allGames != null) 
            {
                if (e.Key == Key.Up)
                {
                    Send($"Up|{JsonConvert.SerializeObject(ViewModelUserSettings)}");
                }
                else if (e.Key == Key.Down)
                {
                    Send($"Down|{JsonConvert.SerializeObject(ViewModelUserSettings)}");
                }
                else if (e.Key == Key.Left)
                {
                    Send($"Left|{JsonConvert.SerializeObject(ViewModelUserSettings)}");
                }
                else if (e.Key == Key.Right)
                {
                    Send($"Right|{JsonConvert.SerializeObject(ViewModelUserSettings)}");
                }
            }
        }
        private void QuitApplication(object sender, System.ComponentModel.CancelEventArgs e)
        {
            receivingUdpClient.Close();
            tRec.Abort();
        }
    }

}