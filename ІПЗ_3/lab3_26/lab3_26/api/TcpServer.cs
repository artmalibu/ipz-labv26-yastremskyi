using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using lab3_26.api.Services;

public class TcpServer
{
    private readonly ItemService _itemService;
    private readonly ILogger _logger;

    public TcpServer(ItemService itemService,
        ILogger<TcpServer> logger)
    {
        _itemService = itemService;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        TcpListener listener = new TcpListener(IPAddress.Any, 5000);
        listener.Start();
        _logger.LogInformation("TCP Server started on port 5000.");

        while (!cancellationToken.IsCancellationRequested)
        {
            var client = await listener.AcceptTcpClientAsync();
            _ = HandleClientAsync(client);
        }
    }

    private async Task HandleClientAsync(TcpClient client)
    {
        _logger.LogInformation("Client connected.");
        using (client)
        using (var stream = client.GetStream())
        {
            var buffer = new byte[1024];
            int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
            string request = Encoding.UTF8.GetString(buffer, 0, bytesRead);

            Console.WriteLine(request);

            try
            {
                // Десеріалізація запиту
                var requestData = JsonSerializer.Deserialize<Dictionary<string, string>>(request);
                if (requestData == null)
                {
                    var response = new { message = "Invalid command." };
                    var jsonResponse = JsonSerializer.Serialize(response);
                    await stream.WriteAsync(Encoding.UTF8.GetBytes(jsonResponse));
                    return;
                }

                var command = requestData["command"].ToLower();
                if (command == "createcategory")
                {
                    bool createSuccess = await _itemService.CreateCategory(requestData["Name"]);
                    var response = new
                    {
                        success = createSuccess,
                        message = createSuccess ? "Category created successfully." : "Invalid Name."
                    };
                    var jsonResponse = JsonSerializer.Serialize(response);
                    await stream.WriteAsync(Encoding.UTF8.GetBytes(jsonResponse));
                }
                else if (command == "createitem")
                {
                    // Отримання назви, назви категорії та місця розташування з запиту
                    string itemName = requestData["Name"];
                    string categoryName = requestData["CategoryName"];
                    string place = requestData["Place"];

                    bool createSuccess = await _itemService.CreateItem(itemName, categoryName, place);
                    var response = new
                    {
                        success = createSuccess,
                        message = createSuccess ? "Item created successfully." : "Invalid Name."
                    };
                    var jsonResponse = JsonSerializer.Serialize(response);
                    await stream.WriteAsync(Encoding.UTF8.GetBytes(jsonResponse));
                }
                else if (command == "getcategories")
                {
                    var categories = await _itemService.GetAllCategories();
                    var response = new
                    {
                        success = true,
                        message = categories
                    };
                    var jsonResponse = JsonSerializer.Serialize(response);
                    await stream.WriteAsync(Encoding.UTF8.GetBytes(jsonResponse));
                }
                else if (command == "getitems")
                {
                    var (success, items) = await _itemService.GetAllItems();
                    var response = new
                    {
                        success = success,
                        message = items.Select(i => new
                            { i.Id, i.Name, i.Place, Category = i.Category.Name })
                    };
                    var jsonResponse = JsonSerializer.Serialize(response);
                    await stream.WriteAsync(Encoding.UTF8.GetBytes(jsonResponse));
                }
                else if (command == "getitembyname")
                {
                    string itemName = requestData["Name"];

                    var (success, item) = await _itemService.GetItemByName(itemName);
                    var response = new
                    {
                        success = success,
                        message = new { item.Id, item.Name, item.Place, Category = item.Category.Name }
                    };
                    var jsonResponse = JsonSerializer.Serialize(response);
                    await stream.WriteAsync(Encoding.UTF8.GetBytes(jsonResponse));
                }
                else if (command == "deleteitem")
                {
                    int itemId = int.Parse(requestData["Id"]);

                    bool deleteSuccess = await _itemService.DeleteItemByName(itemId);
                    var response = new
                    {
                        success = deleteSuccess,
                        message = deleteSuccess ? "Item deleted successfully." : "Item deletion failed."
                    };
                    var jsonResponse = JsonSerializer.Serialize(response);
                    await stream.WriteAsync(Encoding.UTF8.GetBytes(jsonResponse));
                }
                else if (command == "savesensorstatus")
                {
                    int itemId = int.Parse(requestData["ItemId"]);
                    int status = int.Parse(requestData["Status"]);
                    bool isOperational = bool.Parse(requestData["IsOperational"]);

                    bool saveSuccess = await _itemService.SaveSensorStatus(itemId, status, isOperational);
                    var response = new
                    {
                        success = saveSuccess,
                        message = saveSuccess ? "Sensor status saved successfully." : "Failed to save sensor status."
                    };
                    var jsonResponse = JsonSerializer.Serialize(response);
                    await stream.WriteAsync(Encoding.UTF8.GetBytes(jsonResponse));
                }
                else if (command == "getsensorstatus")
                {
                    int itemId = int.Parse(requestData["ItemId"]);

                    var (success, sensorStatus) = await _itemService.GetSensorStatusByItemId(itemId);
                    var response = new
                    {
                        success = success,
                        Status = sensorStatus.Status,
                        IsOperational = sensorStatus.IsOperational
                    };
                    var jsonResponse = JsonSerializer.Serialize(response);
                    await stream.WriteAsync(Encoding.UTF8.GetBytes(jsonResponse));
                }
                else if (command == "isitemoperational")
                {
                    int itemId = int.Parse(requestData["Id"]);

                    var isOperational = await _itemService.IsItemOperational(itemId);
                    var response = new
                    {
                        success = isOperational,
                        message = isOperational.ToString()
                    };
                    var jsonResponse = JsonSerializer.Serialize(response);
                    await stream.WriteAsync(Encoding.UTF8.GetBytes(jsonResponse));
                }
                else if (command == "checkallsensors")
                {
                    var message = await _itemService.CheckAllSensorsOperational();
                    var response = new
                    {
                        success = true,
                        message = message
                    };
                    var jsonResponse = JsonSerializer.Serialize(response);
                    await stream.WriteAsync(Encoding.UTF8.GetBytes(jsonResponse));
                }
                else if (command == "updateitem")
                {
                    int itemId = int.Parse(requestData["Id"]);
                    string newName = requestData["Name"];
                    string categoryName = requestData["Type"];
                    string newPlace = requestData["Place"];

                    bool updateSuccess = await _itemService.UpdateItem(itemId, newName, categoryName, newPlace);
                    var response = new
                    {
                        success = updateSuccess,
                        message = updateSuccess ? "Item updated successfully." : "Failed to update item."
                    };
                    var jsonResponse = JsonSerializer.Serialize(response);
                    await stream.WriteAsync(Encoding.UTF8.GetBytes(jsonResponse));
                }

                else
                {
                    var response = new { message = "Invalid command." };
                    var jsonResponse = JsonSerializer.Serialize(response);
                    await stream.WriteAsync(Encoding.UTF8.GetBytes(jsonResponse));
                }
            }
            catch (JsonException ex)
            {
                var response = new { success = false, message = $"Invalid JSON format: {ex.Message}" };
                var jsonResponse = JsonSerializer.Serialize(response);
                await stream.WriteAsync(Encoding.UTF8.GetBytes(jsonResponse));
            }
            catch (InvalidOperationException ex)
            {
                var response = new
                    { success = false, message = ex.Message };
                var jsonResponse = JsonSerializer.Serialize(response);
                await stream.WriteAsync(Encoding.UTF8.GetBytes(jsonResponse));
            }
            catch (Exception ex)
            {
                var response = new { success = false, message = ex.Message };
                var jsonResponse = JsonSerializer.Serialize(response);
                await stream.WriteAsync(Encoding.UTF8.GetBytes(jsonResponse));
            }
        }
    }
}