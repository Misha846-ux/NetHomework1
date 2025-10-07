using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace TCP_Client;
class Program
{

    static void Main()
    {
        TcpListener listener = new TcpListener(IPAddress.Any, 5000);
        listener.Start();
        Console.WriteLine("Сервер запущено. Очiкування пiдключення...");

        while (true)
        {
            TcpClient client = listener.AcceptTcpClient();
            IPEndPoint remoteEndPoint = client.Client.RemoteEndPoint as IPEndPoint;
            NetworkStream stream = client.GetStream();

            string response = $"date or time";
            byte[] responseBytes = Encoding.UTF8.GetBytes(response);
            stream.Write(responseBytes, 0, responseBytes.Length);

            byte[] buffer = new byte[1024];
            int bytesRead = stream.Read(buffer, 0, buffer.Length);
            string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);

            Console.WriteLine($"отримано рядок: {message}");

            if (message.ToUpper() == "DATE")
            {
                response = $"{DateTime.Now:d}";
            }
            else if(message.ToUpper() == "TIME")
            {
                response = $"{DateTime.Now:t}";
            }
            else
            {
                response = "Invalide argument";
            }
            responseBytes = Encoding.UTF8.GetBytes(response);
            stream.Write(responseBytes, 0, responseBytes.Length);

            stream.Close();
            client.Close();
        }
    }
}
