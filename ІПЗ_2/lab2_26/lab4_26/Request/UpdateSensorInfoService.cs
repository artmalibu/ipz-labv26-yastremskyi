using lab4_26.Entity;

namespace lab4_26.Request;

public class UpdateSensorInfoService
{
    public static async Task<bool> UpdateSensorAsync(Sensor sensor)
    {
        await Task.Delay(200); // імітація асинхронності

        return true;
    }
}
