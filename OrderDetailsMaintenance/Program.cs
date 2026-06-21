namespace OrderDetailsMaintenance
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Saurav Poudel
            AppDomain.CurrentDomain.SetData("DataDirectory", AppContext.BaseDirectory);

            ApplicationConfiguration.Initialize();
            Application.Run(new frmCustomerMaintenance());
        }
    }
}