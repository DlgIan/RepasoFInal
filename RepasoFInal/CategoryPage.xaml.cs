using RepasoFInal.Models;
using RepasoFInal.Services;

namespace RepasoFInal
{
    public partial class CategoryPage : ContentPage
    {
        private readonly InventoryDatabase _database;
        private readonly string _category;

        public CategoryPage(string category, InventoryDatabase database)
        {
            InitializeComponent();
            _category = category;
            _database = database;
            Title = category;
            PageHeading.Text = category;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            LoadItems();
        }

        private void LoadItems()
        {
            ItemsCollection.ItemsSource = _database.GetItems(_category);
        }

        public void Refresh()
        {
            LoadItems();
        }

        private async void OnDeleteCategoryClicked(object sender, EventArgs e)
        {
            bool confirmed = await DisplayAlertAsync(
                "Borrar tabla",
                "¿Quieres eliminar todos los artículos de " + _category + "? Esta acción no se puede deshacer.",
                "Borrar",
                "Cancelar");

            if (confirmed == false)
                return;

            _database.DeleteCategory(_category);
            LoadItems();
            await DisplayAlertAsync("Tabla borrada", "Se ha vaciado " + _category + ".", "Aceptar");
        }
    }
}
