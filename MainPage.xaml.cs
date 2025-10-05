using System.Net;
using System.Net.Sockets;
using System.Text;

namespace HW4
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
            StartClient();
        }
        UdpClient udpClient;
        IPEndPoint serverEP;
        bool isRunning = true;

        async void StartClient()
        {
            try
            {
                udpClient = new UdpClient();
                serverEP = new IPEndPoint(IPAddress.Loopback, 11000);
                byte[] hello = Encoding.UTF8.GetBytes("hello");
                await udpClient.SendAsync(hello, hello.Length, serverEP);
                await Task.Run(ListenServer);
            }
            catch (Exception ex)
            {
                WordLabel.Text = "Помилка: " + ex.Message;
            }
        }

        async Task ListenServer()
        {
            while (isRunning)
            {
                try
                {
                    var result = await udpClient.ReceiveAsync();
                    string msg = Encoding.UTF8.GetString(result.Buffer);

                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        WordLabel.Text = msg.Split('|')[0].Trim();
                        AttemptsLabel.Text = msg.Contains("Залишилось спроб")
                            ? msg.Split('|')[1].Trim()
                            : "";
                    });
                }
                catch
                {
                }
            }
        }

        async void OnSendClicked(object sender, EventArgs e)
        {
            string letter = LetterEditor.Text?.Trim().ToLower();
            if (string.IsNullOrEmpty(letter)) return;

            byte[] data = Encoding.UTF8.GetBytes(letter);
            await udpClient.SendAsync(data, data.Length, serverEP);

            LetterEditor.Text = "";
        }

    }
}

