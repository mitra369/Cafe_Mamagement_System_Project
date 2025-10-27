using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CafeManagementSystem
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            try
            {
                // Enable visual styles for the application
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                // Run the main form
                Application.Run(new Form1());
            }
            catch (Exception ex)
            {
                // Catch any exceptions during the application startup
                MessageBox.Show(
                    $"An unexpected error occurred: {ex.Message}\nPlease ensure the database is properly connected and the server is accessible.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
