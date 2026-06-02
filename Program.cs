namespace InternetKIOSK
{
    public static class AppVersionConfig
    {
        // ★アプリ全体のバージョン情報をここで一括管理！
        public const string AppVersion = "1.0.4";

    }
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // 932 / Shift-JIS Data
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }

        
    }
}