namespace lab4_26.Request;

public class GetCategories
{
    public static async Task<(bool, List<string>)> GetCategoriesAsync()
    {
        await Task.Delay(200); // імітація асинхронності

        return (true, new List<string> { "Temperature", "Humidity", "Pressure", "Motion" });
    }
}
