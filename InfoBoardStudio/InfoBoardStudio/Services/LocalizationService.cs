using System.Globalization;
using System.Threading;

namespace InfoBoardStudio.Services
{
    // Валери Стоянов  F116382
    // Changes the UI culture at runtime so that .resx resources are loaded in the selected language.
    public static class LocalizationService
    {
        // Sets the current UI culture (resources) and current culture (formats).
        // Examples: "en", "bg".
        public static void SetLanguage(string cultureName)
        {
            var culture = new CultureInfo(cultureName);

            // UI text resources (resx) follow CurrentUICulture.
            Thread.CurrentThread.CurrentUICulture = culture;

            // Number/date formats follow CurrentCulture.
            Thread.CurrentThread.CurrentCulture = culture;
        }
    }
}
