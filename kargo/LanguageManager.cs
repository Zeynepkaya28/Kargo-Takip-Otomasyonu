using System;
using System.Globalization;
using System.Threading;

public static class LanguageManager
{
    public static event Action LanguageChanged;

    public static void ChangeLanguage(string culture)
    {
        Thread.CurrentThread.CurrentCulture =
            new CultureInfo(culture);

        Thread.CurrentThread.CurrentUICulture =
            new CultureInfo(culture);

        LanguageChanged?.Invoke(); 
    }
}

