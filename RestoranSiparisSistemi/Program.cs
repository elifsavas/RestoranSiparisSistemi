namespace RestoranSiparisSistemi
{
    internal static class Program
    {
        public static object Veritabani { get; private set; }

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            VeriTabani.BaglantiBaslatDB();
            Application.Run(new Form1());
        }
    }
}