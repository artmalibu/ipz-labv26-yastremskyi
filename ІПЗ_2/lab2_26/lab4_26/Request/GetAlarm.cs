namespace lab4_26.Request;

public class GetAlarm
{
    public static async Task<string> GetAlarmAsync()
    {
        await Task.Delay(200); // імітація асинхронності

        return "Усі датчики функціонують нормально.";
    }
}
