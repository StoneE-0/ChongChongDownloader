using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CCDownloader.Configuration {
    internal static class AppState {
        public static AppConfig Config { get; set; }
        // Paths
        public static readonly string ScoreList = "scores";
        public static readonly string ConfigFile = "config.json";

        // SerializerOptions
        public static readonly JsonSerializerOptions DefaultJsonOptions = new JsonSerializerOptions() {
            WriteIndented = true
        };

        // Encoding
        public static readonly Encoding encoding = Encoding.UTF8;
    }
}
