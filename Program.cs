using MidtermLab.Services;
using MidtermLab.UI;

namespace MidtermLab
{
    class Program
    {
        static void Main(string[] args)
        {
            var inventoryService = new InventoryService();
            var authService = new AuthService();
            var ui = new Consoleui(inventoryService, authService);
            ui.Run();
        }
    }
}