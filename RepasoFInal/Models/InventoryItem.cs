using SQLite;

namespace RepasoFInal.Models
{
    [Table("InventoryItems")]
    public class InventoryItem
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [NotNull]
        public string Name { get; set; } = "";

        [NotNull]
        public string Category { get; set; } = "";

        public int Quantity { get; set; }
    }
}
