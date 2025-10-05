using System.Net;
using System.Net.Sockets;
using System.Text;

namespace HW4server
{
    internal class Program
    {
        static async Task Main()
        {
            int port = 11000;
            using UdpClient udpServer = new UdpClient(port);
            Console.WriteLine($"сервер запущено на порту {port}");

            var clients = new List<IPEndPoint>();

            string[] words = { "телефон", "число", "собака", "людина", "чашка", "машина", "слово" };
            Random rand = new Random();

            string currentWord = words[rand.Next(words.Length)].ToLower();
            char[] display = new string('_', currentWord.Length).ToCharArray();
            int attemptsLeft = 10;

            while (true)
            {
                while (udpServer.Available > 0)
                {
                    IPEndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);
                    byte[] receivedBytes = udpServer.Receive(ref remoteEP);
                    string message = Encoding.UTF8.GetString(receivedBytes).Trim().ToLower();

                    if (!clients.Exists(c => c.Address.Equals(remoteEP.Address) && c.Port == remoteEP.Port))
                    {
                        clients.Add(remoteEP);
                        Console.WriteLine($"Новий клiент: {remoteEP}");
                    }

                    if (message.Length == 1 && char.IsLetter(message[0]))
                    {
                        char guess = message[0];
                        bool found = false;

                        for (int i = 0; i < currentWord.Length; i++)
                        {
                            if (currentWord[i] == guess)
                            {
                                display[i] = guess;
                                found = true;
                            }
                        }

                        if (!found)
                        {
                            attemptsLeft--;
                        }
                    }

                    string displayWord = string.Join(" ", display);
                    string status = $"Слово: {displayWord}   спроби: {attemptsLeft}";

                    if (!new string(display).Contains('_'))
                    {
                        status += "\nВи вгадали слово!";
                        currentWord = words[rand.Next(words.Length)].ToLower();
                        display = new string('_', currentWord.Length).ToCharArray();
                        attemptsLeft = 6;
                    }
                    else if (attemptsLeft <= 0)
                    {
                        status += $"\nВи проиграли! Слово було: {currentWord}";
                        currentWord = words[rand.Next(words.Length)].ToLower();
                        display = new string('_', currentWord.Length).ToCharArray();
                        attemptsLeft = 6;
                    }

                    byte[] sendData = Encoding.UTF8.GetBytes(status);
                    await udpServer.SendAsync(sendData, sendData.Length, remoteEP);
                }

                await Task.Delay(200);
            }
        }
    }
}
