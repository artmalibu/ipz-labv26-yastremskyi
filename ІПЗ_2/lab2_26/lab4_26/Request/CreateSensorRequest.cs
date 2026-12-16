using lab4_26.Entity;

namespace lab4_26.Request
{
    public class CreateSensorRequest
    {
        public static async Task<bool> CreateSensorAsync(Sensor sensor)
        {
            await Task.Delay(200); // імітація асинхронності

            return true;
        }
    }
}
