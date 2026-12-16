using System.Net.Sockets;
using System.Text;
using System.Windows;
using lab4_26.Entity;
using Newtonsoft.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace lab4_26.Request;

public class SensorService
{
    private const string ServerAddress = "localhost"; // Адреса сервера
    private const int ServerPort = 5000; // Порт сервера

    public string GetTemperatureInfo(int sensorStatus)
    {
        // Симуляція отримання інформації з сервера
        return $"Temperature: {sensorStatus}°C";
    }

    public string GetHumidityInfo(int sensorStatus)
    {
        // Симуляція отримання інформації з сервера
        return $"Humidity: {sensorStatus}%";
    }

    public string GetPressureInfo(int sensorStatus)
    {
        // Симуляція отримання інформації з сервера
        return $"Pressure: {sensorStatus} hPa";
    }

    public string GetMotionInfo(int sensorStatus)
    {
        // Симуляція отримання інформації з сервера
        return $"Motion level: {sensorStatus}";
    }

    public string GetSensorInfoByType(Sensor sensor, int sensorStatus)
    {
        switch (sensor.Category)
        {
            case "Temperature":
                return GetTemperatureInfo(sensorStatus);
            case "Humidity":
                return GetHumidityInfo(sensorStatus);
            case "Pressure":
                return GetPressureInfo(sensorStatus);
            case "Motion":
                return GetMotionInfo(sensorStatus);
            default:
                return $"Unknown sensor type, info: {sensorStatus}";
        }
    }

    public static async Task<(bool, int, bool)> GetStatusAsync(Sensor sensor)
    {
        var registerModel = new
        {
            command = "getsensorstatus",
            ItemId = sensor.Id.ToString()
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
                        return (responseObject.success, responseObject.Status, responseObject.IsOperational);
                    }

                    return (responseObject.success, 0, false);
                }
                catch (JsonException ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                    return (false, 0, false);
                }
            }
        }
    }

    public class ResponseWrapper
    {
        public bool success { get; set; }
        public int Status { get; set; }
        public bool IsOperational { get; set; }
    }
}