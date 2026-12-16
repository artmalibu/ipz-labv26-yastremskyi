using lab4_26.Entity;

namespace lab4_26.Request;

public class SensorService
{
    public string GetTemperatureInfo(int sensorStatus)
    {
        return $"Temperature: {sensorStatus}°C";
    }

    public string GetHumidityInfo(int sensorStatus)
    {
        return $"Humidity: {sensorStatus}%";
    }

    public string GetPressureInfo(int sensorStatus)
    {
        return $"Pressure: {sensorStatus} hPa";
    }

    public string GetMotionInfo(int sensorStatus)
    {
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
        await Task.Delay(200); // імітація асинхронності

        return (true, 42, true);
    }
}
