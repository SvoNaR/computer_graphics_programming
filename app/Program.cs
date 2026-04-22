using System;
using System.Threading;
using System.Windows.Forms;

namespace project_PRI122_Smirnov
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += OnThreadException;
            AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }

        private static void OnThreadException(object sender, ThreadExceptionEventArgs e)
        {
            MessageBox.Show(
                "Произошла непредвиденная ошибка в UI-потоке.\n\n" + e.Exception.Message,
                "Критическая ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private static void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            string detail = e.ExceptionObject is Exception ex
                ? ex.Message
                : e.ExceptionObject?.ToString() ?? string.Empty;
            string text = "Произошла непредвиденная ошибка приложения.";
            if (!string.IsNullOrWhiteSpace(detail))
                text += "\n\n" + detail;
            MessageBox.Show(
                text,
                "Критическая ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
