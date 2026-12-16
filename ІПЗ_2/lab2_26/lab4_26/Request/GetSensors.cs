using lab4_26.Entity;

namespace lab4_26.Request;

public class GetSensors
{
    public static async Task<(bool, List<Sensor>)> GetSensorsAsync()
    {
        await Task.Delay(200); // імітація асинхронності

        var sensors = new List<Sensor>
        {
            new Sensor("Термодатчик вітальні", "Temperature", "room_1") { Id = 1 },
            new Sensor("Датчик вологості кухні", "Humidity", "room_2") { Id = 2 },
            new Sensor("Датчик тиску підвалу", "Pressure", "room_3") { Id = 3 },
            new Sensor("Датчик руху коридору", "Motion", "room_4") { Id = 4 },
            new Sensor("Термодатчик спальні", "Temperature", "room_5") { Id = 5 }
        };

        return (true, sensors);
    }
}
