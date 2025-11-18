namespace lemonadeStand
{
    internal static class Program
    {
        public static Boolean inProgress = true;

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]

        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            lemonadeStand waveEngine = new lemonadeStand();
            Application.Run(waveEngine);
        }


    }
}