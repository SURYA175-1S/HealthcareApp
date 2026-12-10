
using System;
using System.Windows;

namespace PerfintHealthcareApp.Services
{
    public static class LanguageService
    {
        public static void SetLanguage(string language)
        {
            string fileName = language switch
            {
                "ta" => "Tamil.xaml",
                "de" => "German.xaml",
                _ => "English.xaml"
            };

            ResourceDictionary dictionary = new ResourceDictionary
            {
                Source = new Uri(
                    "/PerfintHealthcareApp;component/Resources/" + fileName,
                    UriKind.Relative)
            };

            var mergedDictionaries =
                Application.Current.Resources.MergedDictionaries;

            for (int i = mergedDictionaries.Count - 1; i >= 0; i--)
            {
                string? source =
                    mergedDictionaries[i].Source?.OriginalString;

                if (source != null &&
                    (source.Contains("English.xaml") ||
                     source.Contains("Tamil.xaml") ||
                     source.Contains("German.xaml")))
                {
                    mergedDictionaries.RemoveAt(i);
                }
            }

            mergedDictionaries.Add(dictionary);
        }
    }
}
