using lab4_26.Entity;

namespace lab4_26.Request;

public class IsSensorWorking
{
    public static async Task<bool> IsSensorWorkingAsync(Sensor sensor)
    {
        await Task.Delay(200); // імітація асинхронності

        return true;
    }
}
