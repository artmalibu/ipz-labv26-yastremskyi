using System.Net.Sockets;
using System.Text;
using System.Windows;
using lab4_26.Entity;
using Newtonsoft.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace lab4_26.Request
{
    public class CreateSensorRequest
    {
        private const string ServerAddress = "localhost"; // Адреса сервера
        private const int ServerPort = 5000; // Порт сервера

        public static async Task<bool> CreateSensorAsync(Sensor sensor)
        {
            var registerModel = new
            {
                command = "createitem",
                Name = sensor.Name,
                CategoryName = sensor.Category,
                Place = sensor.Place
            };

            var request = JsonSerializer.Serialize(registerModel);
            var bytesToSend = Encoding.UTF8.GetBytes(request);

            using (var client = new TcpClient(ServerAddress, ServerPort))
            {
                using (var stream = client.GetStream())
                {
                    try
                    {
                        await stream.WriteAsync(bytesToSend, 0, bytesToSend.Length);

                        var buffer = new byte[1024];
                        int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                        string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                        dynamic decodedResponse = JsonConvert.DeserializeObject(response);
                        Console.WriteLine(decodedResponse);

                        var responseObject = JsonSerializer.Deserialize<ResponseWrapper>(response);
                        if (responseObject.success)
                        {
                            return responseObject.success;
                        }
                        
                        MessageBox.Show(responseObject.message);
                        return responseObject.success;
                    }
                    catch (JsonException ex)
                    {
                        MessageBox.Show($"Error: {ex.Message}");
                        return false;
                    }
                }
            }
        }

        public class ResponseWrapper
        {
            public bool success { get; set; }
            public string message { get; set; }
        }
    }
}