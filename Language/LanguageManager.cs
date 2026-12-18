using System;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using System.Resources;

using static CCDownloader.Configuration.AppState;

namespace CCDownloader.Language {
    internal static class LanguageManager {
        private static readonly ResourceManager RM = new(
            "CCDownloader.Resources.Languages.Language",
            typeof(LanguageManager).Assembly
        );

        public const string DefaultLanguage = "en-US";

        public static string CurrentLanguage { get; private set; }
        public static ImmutableDictionary<string, string> SupportLang { get; private set; }

        public static event EventHandler LanguageChanged;
        static bool initialized = false;
        public static void Initialize() {
            if(initialized) {
                return;
            }
            SupportLang = CreateSupportedLanguages();
            CurrentLanguage = GetCurrentLanguage();
            initialized = true;
        }
        static ImmutableDictionary<string, string> CreateSupportedLanguages() {
            var builder = ImmutableDictionary.CreateBuilder<string, string>(StringComparer.Ordinal);

            builder.Add("English", "en-US");
            builder.Add("简体中文", "zh-CN");
            builder.Add("繁體中文", "zh-TW");

            return builder.ToImmutable();
        }

        static string GetCurrentLanguage() {
            if(!string.IsNullOrWhiteSpace(Config.Language) &&
                SupportLang.Values.Contains(Config.Language, StringComparer.Ordinal)) {
                return Config.Language;
            }

            var lang = CultureInfo.CurrentUICulture.Name;

            if(SupportLang.Values.Contains(lang, StringComparer.Ordinal)) {
                return lang;
            }

            return DefaultLanguage;
        }

        public static bool SetLanguage(string language) {
            if(string.IsNullOrWhiteSpace(language)){
                return false;
            }

            CultureInfo culture;

            try {
                culture = CultureInfo.GetCultureInfo(language);
            } catch(CultureNotFoundException) {
                return false;
            }

            if(!SupportLang.Values.Contains(
                culture.Name,
                StringComparer.Ordinal
            )) {
                return false;
            }

            if(CurrentLanguage == culture.Name){
                return true;
            }

            CurrentLanguage = culture.Name;

            CultureInfo.CurrentUICulture = culture;
            CultureInfo.DefaultThreadCurrentUICulture = culture;

            LanguageChanged?.Invoke(null, EventArgs.Empty);

            return true;
        }

        public static string Get(string key) {
            if(string.IsNullOrEmpty(key)){
                return key;
            }

            return RM.GetString(
                key,
                CultureInfo.GetCultureInfo(CurrentLanguage)
            ) ?? key;
        }

        public static string GetDisplayName(string language) {
            return SupportLang.FirstOrDefault(
                x => x.Value == language
            ).Key ?? language;
        }
    }
}