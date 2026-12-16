using lab4_26.Entity;

namespace lab4_26.Request;

public class UpdateSensor
{
    public static async Task<bool> UpdateSensorAsync(Sensor sensor, int status, bool isOperational)
    {
        await Task.Delay(200); // імітація асинхронності

        return true;
    }
}
