using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SzyfrAfiniczny.Handlers
{
    public static class ExceptionHandler
    {
        public static void Register()
        {
            AppDomain.CurrentDomain.UnhandledException += Handle;
        }

        private static void Handle(object sender, UnhandledExceptionEventArgs e)
        {
            Exception ex = (Exception)e.ExceptionObject;
            switch (ex)
            {
                case DirectoryNotFoundException dirEx:
                    Console.WriteLine($"Błąd folderu: {dirEx.Message}");
                    break;
                case FileNotFoundException fileEx:
                    Console.WriteLine($"Błąd pliku: {fileEx.Message}");
                    break;
                default:
                    Console.WriteLine($"Nieoczekiwany błąd: {ex.Message}");
                    break;
            }

            // TODO: Zapisać logi
        }
    }
}
