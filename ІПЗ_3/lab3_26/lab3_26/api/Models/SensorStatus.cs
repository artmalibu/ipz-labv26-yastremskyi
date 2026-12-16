namespace lab3_26.api.Models;

public class SensorStatus
{
    public int Id { get; set; }
    public int ItemId { get; set; }
    public int Status { get; set; }
    public bool IsOperational { get; set; }
}