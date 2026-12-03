using RepasoFInal.Models;
using RepasoFInal.Services;

namespace RepasoFInal
{
    public partial class MainPage : ContentPage
    {
        private readonly InventoryDatabase _database;

        public MainPage(InventoryDatabase database)
        {
            InitializeComponent();
            _database = database;
            CategoryPicker.ItemsSource = InventoryCategories.All;
            CategoryPicker.SelectedIndex = 0;
        }

        private async void OnAddClicked(object sender, EventArgs e)
        {
            string name = NameEntry.Text?.Trim() ?? "";
            if (name == "")
            {
                await DisplayAlertAsync("Falta el nombre", "Escribe el nombre del artículo.", "Aceptar");
                return;
            }

            if (CategoryPicker.SelectedItem == null)
            {
                await DisplayAlertAsync("Falta la categoría", "Selecciona una categoría.", "Aceptar");
                return;
            }

            string category = CategoryPicker.SelectedItem.ToString() ?? "";
            int quantity;
            if (!int.TryParse(QuantityEntry.Text, out quantity) || quantity <= 0)
            {
                await DisplayAlertAsync("Cantidad no válida", "Introduce una cantidad entera mayor que cero.", "Aceptar");
                return;
            }

            InventoryItem item = new InventoryItem();
            item.Name = name;
            item.Category = category;
            item.Quantity = quantity;
            _database.SaveItem(item);

            NameEntry.Text = "";
            QuantityEntry.Text = "";
            await DisplayAlertAsync("Artículo añadido", name + " se ha guardado en " + category + ".", "Aceptar");
        }
    }
}
