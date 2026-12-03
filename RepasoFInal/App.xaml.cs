using RepasoFInal.Services;

namespace RepasoFInal
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            InventoryDatabase database = new InventoryDatabase();
            return new Window(new AppShell(database));
        }
    }
}