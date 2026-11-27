using Common.Classes;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static Common.Classes.Snakes;

namespace Snake
{
    internal class Program
    {
        public static List<Leaders> Leaders = new List<Leaders>();
        public static List<ViewModelUserSettings> remoteIpAddress = new List<ViewModelUserSettings>();
        public static List<ViewModelGames> viewModelGames = new List<ViewModelGames>();
        public static int localport = 5001;
        public static int MaxSpeed = 15;
        public static int _nextSnakeId = 1; // Стартуем с 1, чтобы 0 не путался с "пустым" ID
        static void Main(string[] args)
        {
            try
            {
                Thread tRec = new Thread(new ThreadStart(Reciever));
                tRec.Start();

                Thread tTime = new Thread(Timer);
                tTime.Start();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Возникло исключение: " + ex.ToString() + "\n " + ex.Message);
            }
        }

        private static void Send()
        {
            // Вставь это ПЕРЕД Send(); (вне цикла foreach, либо в конце цикла)
            if (remoteIpAddress.Count > 0)
            {
                var debugGame = viewModelGames.Find(x => x.IdSnake == remoteIpAddress[0].IdSnake);
                if (debugGame != null)
                {
                    Console.WriteLine($"[DEBUG] Голова змейки: X={debugGame.SnakesPlayers.points[0].X}, Y={debugGame.SnakesPlayers.points[0].Y}, Dir={debugGame.SnakesPlayers.direction}");
                }
            }
            foreach (ViewModelUserSettings User in remoteIpAddress)
            {
                UdpClient sender = new UdpClient();
                IPEndPoint endPoint = new IPEndPoint(
                    IPAddress.Parse(User.IPAddress),
                    int.Parse(User.Port));
                try
                {
                    byte[] bytes = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(viewModelGames.Find(x => x.IdSnake == User.IdSnake)));

                    sender.Send(bytes, bytes.Length, endPoint);

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"Отпраавил данные пользователю: {User.IPAddress}:{User.Port}");
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Возникло исключение: " + ex.ToString() + "\n  " + ex.Message);
                }
                finally
                {
                    sender.Close();
                }
            }

        }

        public static void Reciever()
        {
            UdpClient recievingUdpClient = new UdpClient(localport);

            IPEndPoint RemoteIpEndPoint = null;

            try
            {
                Console.WriteLine("Команды сервера: ");
                while (true)
                {
                    byte[] recieveBytes = recievingUdpClient.Receive(
                        ref RemoteIpEndPoint);

                    string returnData = Encoding.UTF8.GetString(recieveBytes);

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Получил команду: " + returnData.ToString());

                    if (returnData.ToString().Contains("/start"))
                    {
                        string[] dataMessage = returnData.ToString().Split('|');
                        ViewModelUserSettings viewModelUserSettings = JsonConvert.DeserializeObject<ViewModelUserSettings>(dataMessage[1]);

                        Console.WriteLine($"подключился пользователь: {viewModelUserSettings.IPAddress}: {viewModelUserSettings.Port}");

                        // 1. Создаем змейку (получаем ID)
                        int id = AddSnake();
                        viewModelUserSettings.IdSnake = id;

                        // 2. Только теперь добавляем пользователя
                        remoteIpAddress.Add(viewModelUserSettings);
                    }
                    else
                    {
                        string[] dataMessage = returnData.ToString().Split('|');

                        ViewModelUserSettings viewModelUserSettings = JsonConvert.DeserializeObject<ViewModelUserSettings>(dataMessage[1]);

                        // 1. Ищем пользователя по IP и порту
                        var user = remoteIpAddress.Find(x => x.IPAddress == viewModelUserSettings.IPAddress
                                                          && x.Port == viewModelUserSettings.Port);

                        if (user != null)
                        {
                            // 2. Ищем ИГРУ этого пользователя по IdSnake (а не по индексу!)
                            var game = viewModelGames.Find(x => x.IdSnake == user.IdSnake);

                            if (game != null)
                            {
                                string cmd = dataMessage[0];

                                if (cmd == "Up" && game.SnakesPlayers.direction != Snakes.Direction.Down)
                                    game.SnakesPlayers.direction = Snakes.Direction.Up;

                                else if (cmd == "Down" && game.SnakesPlayers.direction != Snakes.Direction.Up)
                                    game.SnakesPlayers.direction = Snakes.Direction.Down;

                                else if (cmd == "Left" && game.SnakesPlayers.direction != Snakes.Direction.Right)
                                    game.SnakesPlayers.direction = Snakes.Direction.Left;

                                else if (cmd == "Right" && game.SnakesPlayers.direction != Snakes.Direction.Left)
                                    game.SnakesPlayers.direction = Snakes.Direction.Right;

                                Console.WriteLine($"[DEBUG] Игрок {user.Name} нажал {cmd}. Новое направление: {game.SnakesPlayers.direction}");
                            }
                            else
                            {
                                Console.WriteLine($"[DEBUG] Не найдена игра для пользователя с ID {user.IdSnake}");
                            }
                        }
                        else
                        {
                            Console.WriteLine($"[DEBUG] Не найден пользователь с IP {viewModelUserSettings.IPAddress} и портом {viewModelUserSettings.Port}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Возникло исключение: " + ex.ToString() + "\n  " + ex.Message);
            }
        }

        public static int AddSnake()
        {
            ViewModelGames viewModelGamesPlayer = new ViewModelGames();
            viewModelGamesPlayer.SnakesPlayers = new Snakes()
            {
                points = new List<Snakes.Point>()
        {
            new Snakes.Point() {X=30, Y = 10},
            new Snakes.Point() {X=20, Y = 10},
            new Snakes.Point() {X=10, Y = 10},
        },
                direction = Snakes.Direction.Right
            };
            viewModelGamesPlayer.Points = new Snakes.Point(new Random().Next(10, 783), new Random().Next(10, 410));

            // ВАЖНО: Присваиваем уникальный ID
            viewModelGamesPlayer.IdSnake = _nextSnakeId++;

            viewModelGames.Add(viewModelGamesPlayer);

            return viewModelGamesPlayer.IdSnake; // Возвращаем именно ID, а не индекс
        }

        public static void Timer()
        {
            while (true)
            {
                try
                {
                    Thread.Sleep(100);

                    // 1. Обработка мертвых змеек
                    List<ViewModelGames> RemoteSnakes = viewModelGames.FindAll(x => x.SnakesPlayers.GameOver);

                    if (RemoteSnakes.Count > 0)
                    {
                        foreach (ViewModelGames DeadSnake in RemoteSnakes)
                        {
                            var user = remoteIpAddress.Find(x => x.IdSnake == DeadSnake.IdSnake);
                            if (user != null)
                            {
                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine($"Отключил пользователя: {user.IPAddress}: {user.Port}");
                                remoteIpAddress.RemoveAll(x => x.IdSnake == DeadSnake.IdSnake);
                            }
                        }
                        viewModelGames.RemoveAll(x => x.SnakesPlayers.GameOver);
                    }

                    // 2. Движение и логика для каждого живого игрока
                    foreach (ViewModelUserSettings User in remoteIpAddress.ToList())
                    {
                        var game = viewModelGames.Find(x => x.IdSnake == User.IdSnake);
                        if (game == null) continue;

                        Snakes Snake = game.SnakesPlayers;

                        // --- ДВИЖЕНИЕ ---
                        for (int i = Snake.points.Count - 1; i >= 0; i--)
                        {
                            if (i != 0)
                            {
                                Snake.points[i] = new Snakes.Point() { X = Snake.points[i - 1].X, Y = Snake.points[i - 1].Y };
                            }
                            else
                            {
                                int Speed = 10 + (int)Math.Round(Snake.points.Count / 20f);
                                if (Speed > MaxSpeed) Speed = MaxSpeed;

                                if (Snake.direction == Snakes.Direction.Right)
                                    Snake.points[i] = new Snakes.Point() { X = Snake.points[i].X + Speed, Y = Snake.points[i].Y };
                                else if (Snake.direction == Snakes.Direction.Down)
                                    Snake.points[i] = new Snakes.Point() { X = Snake.points[i].X, Y = Snake.points[i].Y + Speed };
                                else if (Snake.direction == Snakes.Direction.Up)
                                    Snake.points[i] = new Snakes.Point() { X = Snake.points[i].X, Y = Snake.points[i].Y - Speed };
                                else if (Snake.direction == Snakes.Direction.Left)
                                    Snake.points[i] = new Snakes.Point() { X = Snake.points[i].X - Speed, Y = Snake.points[i].Y };
                            }
                        }

                        // --- ПРОВЕРКА СТЕН ---
                        if (Snake.points[0].X <= 0 || Snake.points[0].X >= 793)
                        {
                            Snake.GameOver = true;
                        }
                        else if (Snake.points[0].Y <= 0 || Snake.points[0].Y >= 420)
                        {
                            Snake.GameOver = true;
                        }

                        // --- ПРОВЕРКА САМОПЕРЕСЕЧЕНИЯ ---
                        if (!Snake.GameOver && Snake.direction != Snakes.Direction.Start)
                        {
                            for (int i = 1; i < Snake.points.Count; i++)
                            {
                                if (Math.Abs(Snake.points[0].X - Snake.points[i].X) <= 1 &&
                                    Math.Abs(Snake.points[0].Y - Snake.points[i].Y) <= 1)
                                {
                                    Snake.GameOver = true;
                                    break;
                                }
                            }
                        }

                        // --- ПОЕДАНИЕ ЯБЛОКА ---
                        if (!Snake.GameOver &&
                            Snake.points[0].X >= game.Points.X - 15 && Snake.points[0].X <= game.Points.X + 15 &&
                            Snake.points[0].Y >= game.Points.Y - 15 && Snake.points[0].Y <= game.Points.Y + 15)
                        {
                            game.Points = new Snakes.Point(
                                new Random().Next(10, 783),
                                new Random().Next(10, 410));

                            Snake.points.Add(new Snakes.Point()
                            {
                                X = Snake.points[Snake.points.Count - 1].X,
                                Y = Snake.points[Snake.points.Count - 1].Y
                            });

                            LoadLeaders();
                            Leaders.Add(new Leaders()
                            {
                                Name = User.Name,
                                Points = Snake.points.Count - 3
                            });
                            Leaders = Leaders.OrderByDescending(x => x.Points).ThenBy(x => x.Name).ToList();

                            game.Top = Leaders.FindIndex(x => x.Points == Snake.points.Count - 3 && x.Name == User.Name) + 1;
                        }

                        // --- ЗАПИСЬ РЕЗУЛЬТАТА ПРИ СМЕРТИ ---
                        if (Snake.GameOver)
                        {
                            LoadLeaders();
                            Leaders.Add(new Leaders()
                            {
                                Name = User.Name,
                                Points = Snake.points.Count - 3
                            });
                            SaveLeaders();
                        }
                    }

                    // 3. Отправка данных клиентам
                    Send();
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Ошибка в Timer: " + ex.Message);
                }
            }
        }

        public static void SaveLeaders()
        {
            string json = JsonConvert.SerializeObject(Leaders);
            StreamWriter SW = new StreamWriter("./leaders.txt");
            SW.WriteLine(json);
            SW.Close();
        }

        public static void LoadLeaders()
        {
            if (File.Exists("./leaders.txt"))
            {
                StreamReader SR = new StreamReader("./leaders.txt");
                string json = SR.ReadLine();
                SR.Close();
                if (!string.IsNullOrEmpty(json))
                {
                    Leaders = JsonConvert.DeserializeObject<List<Leaders>>(json);
                }
                else
                {
                    Leaders = new List<Leaders>();

                }
            }
            else
            {
                Leaders = new List<Leaders>();
            }
        }
    }
}

