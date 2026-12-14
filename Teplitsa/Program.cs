using System;
using System.Windows.Forms;
using Teplitsa.Models;
using Teplitsa.Views;
using Teplitsa.Controllers;

namespace Teplitsa
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var model = new GameModel();
            var controller = new GameController(model);
            var form = new GameForm();

            form.SetGame(model, controller);
            Application.Run(form);
        }
    }
}
