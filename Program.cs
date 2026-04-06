// Entry point of the application.
// Configures the app for Windows Forms and launches the main form.

using System;
using System.Windows.Forms;

namespace CalculatorApp
{
    internal static class Program
    {
        [STAThread] // Required for Windows Forms — sets the COM threading model
        static void Main()
        {
            // Enable modern visual styles and compatible text rendering
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Start the application with Form1 as the main window
            Application.Run(new Form1());
        }
    }
}