namespace lab3_26.api.Models;

public class Item
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Place { get; set; }
    public int CategoryId { get; set; }
    public Category Category { get; set; }

    public ICollection<SensorStatus> SensorStatuses { get; set; } = new List<SensorStatus>();
}