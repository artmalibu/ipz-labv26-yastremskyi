using lab3_26.api.Models;
using Microsoft.EntityFrameworkCore;

namespace lab3_26.api.Services;

public class ItemService
{
    private readonly AppDbContext _context;

    public ItemService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> CreateCategory(string name)
    {
        try
        {
            // Перевірка наявності категорії
            var existingCategory = await _context.Categories.FirstOrDefaultAsync(c => c.Name == name);
            if (existingCategory != null)
            {
                throw new InvalidOperationException("The category already exists.");
            }

            // Створення нової категорії
            var newCategory = new Category
            {
                Name = name
            };

            _context.Categories.Add(newCategory);
            var result = await _context.SaveChangesAsync();
            return result > 0;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Error: {ex.Message}");
        }
    }


    public async Task<bool> CreateItem(string name, string categoryName, string place)
    {
        try
        {
            // Знайти предмет за назвою
            var existingItem = await _context.Items.FirstOrDefaultAsync(u => u.Name == name);

            if (existingItem != null)
            {
                throw new InvalidOperationException("The item already exists.");
            }

            var category = await _context.Categories.FirstOrDefaultAsync(c => c.Name == categoryName);
            if (category == null)
            {
                throw new InvalidOperationException("The specified category does not exist.");
            }

            var newItem = new Item
            {
                Name = name,
                CategoryId = category.Id,
                Place = place
            };

            _context.Items.Add(newItem);
            var result = await _context.SaveChangesAsync();
            return result > 0;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Error: {ex.Message}");
        }
    }
    
    public async Task<bool> UpdateItem(int id, string newName, string categoryName, string newPlace)
    {
        try
        {
            // Перевіряємо, чи існує предмет з заданим id
            var item = await _context.Items.FirstOrDefaultAsync(i => i.Id == id);
            if (item == null)
            {
                throw new InvalidOperationException("Item not found.");
            }

            // Перевіряємо, чи існує предмет з новою назвою, відмінний від поточного
            var existingItem = await _context.Items.FirstOrDefaultAsync(i => i.Name == newName && i.Id != id);
            if (existingItem != null)
            {
                throw new InvalidOperationException("The name already exists.");
            }

            // Перевіряємо, чи існує категорія
            var category = await _context.Categories.FirstOrDefaultAsync(c => c.Name == categoryName);
            if (category == null)
            {
                throw new InvalidOperationException("The specified category does not exist.");
            }

            // Оновлюємо дані про предмет
            item.Name = newName;
            item.CategoryId = category.Id;
            item.Place = newPlace;

            // Зберігаємо зміни
            var result = await _context.SaveChangesAsync();
            return result > 0;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Error: {ex.Message}");
        }
    }


    public async Task<List<string>> GetAllCategories()
    {
        try
        {
            var categories = await _context.Categories
                .Select(c => c.Name)
                .ToListAsync();

            return categories;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Error: {ex.Message}");
        }
    }

    public async Task<(bool success, List<Item> items)> GetAllItems()
    {
        try
        {
            // Отримуємо всі предмети з бази даних
            var items = await _context.Items
                .Include(i => i.Category)
                .ToListAsync();

            return (true, items);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Error: {ex.Message}");
        }
    }

    public async Task<(bool success, Item item)> GetItemByName(string name)
    {
        try
        {
            var item = await _context.Items
                .Include(i => i.Category)
                .FirstOrDefaultAsync(i => i.Name == name);

            if (item == null)
            {
                return (false, null);
            }

            return (true, item);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Error: {ex.Message}");
        }
    }

    public async Task<bool> DeleteItemByName(int id)
    {
        try
        {
            // Знайдемо предмет за назвою
            var item = await _context.Items
                .Include<Item, object>(i => i.SensorStatuses) // Include sensor statuses to remove them
                .FirstOrDefaultAsync(i => i.Id == id);

            if (item == null)
            {
                throw new InvalidOperationException("Item not found.");
            }

            // Видалити всі статуси сенсора, пов'язані з предметом
            _context.SensorStatuses.RemoveRange(item.SensorStatuses);

            // Видаляємо предмет з контексту
            _context.Items.Remove(item);

            // Зберігаємо зміни
            var result = await _context.SaveChangesAsync();
            return result > 0;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Error: {ex.Message}");
        }
    }

    public async Task<bool> SaveSensorStatus(int itemId, int status, bool isOperational)
    {
        try
        {
            // Check if the item exists
            var itemExists = await _context.Items.AnyAsync(i => i.Id == itemId);
            if (!itemExists)
            {
                throw new InvalidOperationException("The specified item does not exist.");
            }

            // Check if the sensor status already exists
            var existingSensorStatus = await _context.SensorStatuses
                .FirstOrDefaultAsync(ss => ss.ItemId == itemId);

            if (existingSensorStatus != null)
            {
                // Update the existing sensor status
                existingSensorStatus.Status = status;
                existingSensorStatus.IsOperational = isOperational;
            }
            else
            {
                // Create a new sensor status record
                var sensorStatus = new SensorStatus
                {
                    ItemId = itemId,
                    Status = status,
                    IsOperational = isOperational
                };

                _context.SensorStatuses.Add(sensorStatus);
            }

            // Save changes
            var result = await _context.SaveChangesAsync();
            return result > 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            throw new InvalidOperationException($"Error: {ex.Message}");
        }
    }


    public async Task<(bool success, SensorStatus sensorStatus)> GetSensorStatusByItemId(int itemId)
    {
        try
        {
            var sensorStatus = await _context.SensorStatuses
                .FirstOrDefaultAsync(ss => ss.ItemId == itemId);

            return (sensorStatus != null, sensorStatus); // success true, if sensorStatus is found
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Error: {ex.Message}");
        }
    }


    public async Task<bool> IsItemOperational(int itemId)
    {
        try
        {
            var sensorStatus = await _context.SensorStatuses
                .FirstOrDefaultAsync(ss => ss.ItemId == itemId);

            return sensorStatus.IsOperational; // Повертаємо статус роботоздатності
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Error: {ex.Message}");
        }
    }

    public async Task<string> CheckAllSensorsOperational()
    {
        try
        {
            // Отримати всі предмети разом із їх статусами сенсорів
            var items = await _context.Items
                .Include(i => i.SensorStatuses)
                .ToListAsync();

            foreach (var item in items)
            {
                foreach (var sensor in item.SensorStatuses)
                {
                    // Якщо знайдено сенсор, що не працює, повернути повідомлення з його назвою
                    if (!sensor.IsOperational)
                    {
                        return $"Датчик {item.Name} не функціонує.";
                    }
                }
            }

            // Якщо всі сенсори працюють, повернути повідомлення про відсутність загрози
            return "Загроза відсутня.";
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Error: {ex.Message}");
        }
    }
}