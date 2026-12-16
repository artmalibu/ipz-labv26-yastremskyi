namespace lab4_26.Entity;

public class Sensor
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Category { get; set; }
    public string Place { get; set; }

    public Sensor(string name, string category, string place)
    {
        Name = name;
        Category = category;
        Place = place;
    }
    
}