using RepasoFInal.Models;
using RepasoFInal.Services;

namespace RepasoFInal;

public partial class AppShell : Shell
{
    private readonly InventoryDatabase _database;

    public AppShell(InventoryDatabase database)
    {
        InitializeComponent();
        _database = database;

        var pages = new FlyoutItem
        {
            Title = "Inventario",
            FlyoutDisplayOptions = FlyoutDisplayOptions.AsMultipleItems
        };

        pages.Items.Add(new ShellContent
        {
            Title = "Añadir artículo",
            Content = new MainPage(_database)
        });

        foreach (var category in InventoryCategories.All)
        {
            pages.Items.Add(new ShellContent
            {
                Title = category,
                Content = new CategoryPage(category, _database)
            });
        }

        Items.Add(pages);

        var deleteInventoryItem = new MenuItem { Text = "Borrar todo el inventario" };
        deleteInventoryItem.Clicked += OnDeleteInventoryClicked;
        Items.Add(deleteInventoryItem);
    }

    private async void OnDeleteInventoryClicked(object? sender, EventArgs e)
    {
        var confirmed = await DisplayAlertAsync(
            "Borrar inventario",
            "¿Quieres eliminar todos los artículos de todas las categorías? Esta acción no se puede deshacer.",
            "Borrar todo",
            "Cancelar");

        if (!confirmed)
            return;

        _database.DeleteAll();
        if (CurrentPage is CategoryPage categoryPage)
            categoryPage.Refresh();

        await DisplayAlertAsync("Inventario borrado", "Se han eliminado todos los artículos.", "Aceptar");
    }
}
