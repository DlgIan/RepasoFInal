using RepasoFInal.Models;
using SQLite;

namespace RepasoFInal.Services
{
    public class InventoryDatabase
    {
        private readonly SQLiteConnection _database;

        public InventoryDatabase()
        {
            string databasePath = Path.Combine(FileSystem.AppDataDirectory, "supermarket-inventory.db3");
            _database = new SQLiteConnection(databasePath);
            _database.CreateTable<InventoryItem>();
        }

        public List<InventoryItem> GetItems(string category)
        {
            return _database.Table<InventoryItem>()
                .Where(item => item.Category == category)
                .OrderBy(item => item.Name)
                .ToList();
        }

        public void SaveItem(InventoryItem item)
        {
            _database.Insert(item);
        }

        public void DeleteCategory(string category)
        {
            _database.Execute("DELETE FROM InventoryItems WHERE Category = ?", category);
        }

        public void DeleteAll()
        {
            _database.DeleteAll<InventoryItem>();
        }
    }
}
